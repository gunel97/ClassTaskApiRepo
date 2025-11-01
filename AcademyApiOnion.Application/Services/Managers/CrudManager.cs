using AcademyApiOnion.Application.Dtos.Pagination;
using AcademyApiOnion.Application.Services.Interfaces;
using AcademyApiOnion.Domain.Entities;
using AcademyApiOnion.Domain.Pagination;
using AcademyApiOnion.Domain.Repositories;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AcademyApiOnion.Application.Services.Managers
{
    public class CrudManager<TDto, TCreateDto, TUpdateDto, TEntity>
        : ICrudServiceAsync<TDto, TCreateDto, TUpdateDto, TEntity>
        where TEntity:Entity
    {
        protected readonly IRepositoryAsync<TEntity> RepositoryAsync;
        protected readonly IMapper Mapper;

        public CrudManager(IMapper mapper, IRepositoryAsync<TEntity> repositoryAsync)
        {
            Mapper = mapper;
            RepositoryAsync = repositoryAsync;
        }

        public virtual async Task<TDto?> CreateAsync(TCreateDto createDto)
        {
            var mappedEntity = Mapper.Map<TCreateDto, TEntity>(createDto);

            var createdEntity = await RepositoryAsync.CreateAsync(mappedEntity);

            if (createdEntity == null)
                throw new Exception("Cannot create entity");

            var result = Mapper.Map<TEntity, TDto>(createdEntity);

            return result;
        }

        public virtual async Task DeleteAsync(int id)
        {
            await RepositoryAsync.DeleteAsync(id);
        }

        public virtual async Task<IList<TDto>> GetAllAsync(Expression<Func<TEntity, bool>>? predicate = null, params string[] includes)
        {
            var entities = await RepositoryAsync.GetAllAsync(predicate, includes);

            var dtos = Mapper.Map<IList<TEntity>, IList<TDto>>(entities);

            return dtos;
        }

        public virtual async Task<PageResultDto<TDto>> GetAllWithPaginationAsync(Expression<Func<TEntity, bool>>? predicate = null, int page=1, int size=10, params string[] includes)
        {
            var entities = await RepositoryAsync.GetAllWithPaginationAsync(predicate,page, size, includes);

            var dtos = Mapper.Map<PageResult<TEntity>, PageResultDto<TDto>>(entities);

            return dtos;
        }

        public virtual async Task<TDto?> GetAsync(Expression<Func<TEntity, bool>> predicate, params string[] includes)
        {
            var entity = await RepositoryAsync.GetAsync(predicate, includes);
            
            if (entity == null) 
                throw new Exception("Not found");

            var dto = Mapper.Map<TEntity, TDto>(entity);

            return dto;
        }

        public virtual async Task<TDto?> GetByIdAsync(int id)
        {
            var entity =  await RepositoryAsync.GetByIdAsync(id);

            if (entity == null)
                throw new Exception("Not found");

            var dto = Mapper.Map<TEntity, TDto>(entity);

            return dto;
        }

        public virtual async Task<TDto?> UpdateAsync(int id, TUpdateDto updateDto)
        {
            var entity = await RepositoryAsync.GetByIdAsync(id);

            if (entity == null)
                throw new Exception("Not found");

            entity = Mapper.Map(updateDto, entity);

            var updatedEntity = await RepositoryAsync.UpdateAsync(entity);
            
            if (updatedEntity == null)
                throw new Exception("Can not updated");

            var result = Mapper.Map<TEntity, TDto>(updatedEntity);

            return result;
        }
    }
}
