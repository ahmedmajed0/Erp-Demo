using BL.Contracts.GeneralService.CMS;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Category;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Services.Base;
using Common.Enumerations.Attachment;
using Common.StaticClasses;
using DAL.Contracts.Repositories;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Attachment;
using Domains.Entities.Category;
using Microsoft.AspNetCore.Http;
using Resources;
using Serilog;
using Shared.DTOs.Attachment;
using Shared.DTOs.Category;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Attachment
{
    public class AttachmentService : BaseService<TbAttachment, AttachmentDto>, IAttachmentService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileUploadService _fileUploadService;


        public AttachmentService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IFileUploadService fileUploadService)
            : base(unitOfWork.TableRepository<TbAttachment>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _fileUploadService = fileUploadService;
        }


        public async Task<OperationResult> UploadAttachmentsAsync(UploadAttachmentsDto uploadAttachmentsDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();


                // first will check if he updates  existingAttachments or not
                var oldAttachments = await _unitOfWork.TableRepository<TbAttachment>().GetAsync(a => a.ReferenceId == uploadAttachmentsDto.ReferenceId);

                if (oldAttachments != null && oldAttachments.Any())
                {
                    var existingIds = uploadAttachmentsDto.ExistingAttachments?.Select(a => a.Id).ToHashSet() ?? new HashSet<Guid>();

                    foreach (var oldAttachment in oldAttachments)
                    {
                        // If old attachment is not in the existing list, delete it
                        if (!existingIds.Contains(oldAttachment.Id))
                        {
                            // Delete from database
                            await _unitOfWork.TableRepository<TbAttachment>().DeleteAsync(oldAttachment.Id);

                            // Delete physical file from disk
                            if (!string.IsNullOrEmpty(oldAttachment.FileName))
                            {
                                await _fileUploadService.DeleteFileAsync(
                                    oldAttachment.FileName,
                                    uploadAttachmentsDto.UploadPath
                                );
                            }
                        }
                    }
                }

                List<AttachmentDto> newAttachmentDtos = new List<AttachmentDto>();

                if (uploadAttachmentsDto.NewAttachments != null && uploadAttachmentsDto.NewAttachments.Count > 0)
                {
                    // Validate file count
                    if (uploadAttachmentsDto.NewAttachments.Count > FileUploadConfig.MaxFiles)
                    {
                        return OperationResult.FailureResult(
                            string.Format(FormResources.Attachment_TooManyFiles, FileUploadConfig.MaxFiles));
                    }

                    foreach (var file in uploadAttachmentsDto.NewAttachments)
                    {
                        if (file == null || file.Length <= 0) continue;

                        // Validate file size
                        if (file.Length > FileUploadConfig.MaxFileSizeBytes)
                        {
                            return OperationResult.FailureResult(
                                string.Format(ValidationResources.Attachment_FileSizeExceeded, file.FileName, 5));
                        }

                        // Validate file extension
                        if (!FileUploadConfig.IsAllowedExtension(file.FileName))
                        {
                            return OperationResult.FailureResult(
                                string.Format(ValidationResources.Attachment_InvalidFileType, file.FileName));
                        }

                        // Upload file
                        var fileName = await _fileUploadService.UploadFileAsync(
                            file, uploadAttachmentsDto.UploadPath);

                        if (string.IsNullOrEmpty(fileName))
                        {
                            return OperationResult.FailureResult(
                                string.Format("Failed to upload file: {0}", file.FileName));
                        }

                        newAttachmentDtos.Add(new AttachmentDto
                        {
                            FileName = file.FileName,
                            FileType = file.ContentType ?? string.Empty,
                            FileSize = file.Length,
                            FilePath = fileName,
                            ReferenceId = uploadAttachmentsDto.ReferenceId,
                            ReferenceType = uploadAttachmentsDto.ReferenceType
                        });
                    }

                    // Save new attachments to database
                    var entities = _mapper.MapList<AttachmentDto, TbAttachment>(newAttachmentDtos);
                    await _unitOfWork.TableRepository<TbAttachment>().AddRangeAsync(entities);
                }





                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();

            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while saving attachments", ex);
                throw;
            }
        }

        public async Task<List<AttachmentDto>> GetAttachmentsByReferenceIdAsync(Guid referenceId)
        {
            try
            {
                var attachments = await _unitOfWork.TableRepository<TbAttachment>().GetAsync(a => a.ReferenceId == referenceId);
                return _mapper.MapList<TbAttachment, AttachmentDto>(attachments).ToList();
            }
            catch (Exception ex)
            {
                _logger.Error($"Error in GetAttachmentsByReferenceIdAsync: {ex}");
                throw;
            }
        }
    }
}
