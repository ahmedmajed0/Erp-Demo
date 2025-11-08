using AutoMapper;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Package;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Package;
using Shared.DTOs.Package;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Package
{
    public class PlanFieldsService : BaseService<TbPlanField, PlanFieldDto>, IPlanFieldsService
    {
        private readonly ITableRepository<TbPlanField> _baseRepository;
        private readonly IBaseMapper _mapper;

        public PlanFieldsService(ITableRepository<TbPlanField> baseRepository, IBaseMapper mapper)
            : base(baseRepository, mapper)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanFieldDto>> GetFieldsByPackageIdAsync(Guid packageId)
        {
            var listEntities =await _baseRepository.GetAsync( a =>  a.PackageId == packageId && a.IsDeleted == false );
            var dtos = _mapper.MapList<TbPlanField, PlanFieldDto>(listEntities);
            return dtos;
        }
    }
}
