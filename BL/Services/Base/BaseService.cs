using BL.Contracts.IMapper;
using BL.Contracts.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Base;

namespace BL.Services.Base
{
    public abstract class BaseService<TS, TD> : IBaseService<TS, TD> where TS : BaseEntity
    {
        private readonly ITableRepository<TS> _baseRepository;
        private readonly IBaseMapper _mapper;
        public BaseService(ITableRepository<TS> baseRepository, IBaseMapper mapper)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
        }

        public virtual async Task<TD> FindByIdAsync(Guid Id)
        {
            var entity = await _baseRepository.FindByIdAsync(Id);
            var dto = _mapper.MapModel<TS, TD>(entity);
            return dto;
        }

        public virtual async Task<IEnumerable<TD>> GetAllAsync()
        {
            var entitiesList = await _baseRepository.GetAllAsync();
            var dtoList = _mapper.MapList<TS, TD>(entitiesList);
            return dtoList;
        }

        public virtual async Task<bool> SaveAsync(TD dto, Guid userId)
        {
            var entity = _mapper.MapModel<TD, TS>(dto);
            var result = await _baseRepository.SaveAsync(entity, userId);
            return result.Success;
        }

        public async Task<bool> CreateAsync(TD dto, Guid creatorId)
        {
            var entity = _mapper.MapModel<TD, TS>(dto);
            var result = await _baseRepository.CreateAsync(entity, creatorId);
            return result.Success;
        }

        public async Task<bool> UpdateAsync(TD dto, Guid updaterId)
        {
            var entity = _mapper.MapModel<TD, TS>(dto);
            var result = await _baseRepository.UpdateAsync(entity, updaterId);
            return result.Success;
        }

        public virtual async Task<bool> DeleteAsync(Guid id, Guid userId)
        {
            return await _baseRepository.UpdateCurrentStateAsync(id, userId);
        }

    }
}
