using AutoMapper;
using FreeCourse.Services.Catalog.Dtos;
using FreeCourse.Services.Catalog.Models;
using FreeCourse.Services.Catalog.Settings;
using FreeCourse.Shared.Dtos;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FreeCourse.Services.Catalog.Services
{
    public class CategoryService:ICategoryServices
    {
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMapper _mapper;

        public CategoryService(/*IMongoCollection<Category> categoryCollection,*/ IMapper mapper, IDatebaseSettings datebaseSettings)
        {
            var client = new MongoClient(datebaseSettings.ConnectionString);

            var database = client.GetDatabase(datebaseSettings.DatabaseName);

            _categoryCollection = database.GetCollection<Category>(datebaseSettings.CategoryCollectionName);
            _mapper = mapper;
        }

        public async Task<Response<List<CategoryDto>>> GetAllAsync()
        {

            var categories = await _categoryCollection.Find(category=>true).ToListAsync();
           
            return Response<List<CategoryDto>>.Success(_mapper.Map<List<CategoryDto>>(categories),200);
        }

        public async Task<Response<CategoryDto>> CreateAsync(CategoryDto categoryDto)
        {
            var category = _mapper.Map<Category>(categoryDto);
            await _categoryCollection.InsertOneAsync(category);

            return Response<CategoryDto>.Success(_mapper.Map<CategoryDto>(category),200);
        }
        public async Task<Response<CategoryDto>> GetByIdAsync(string Id)
        {
            var category = await _categoryCollection.Find<Category>(x => x.Id == Id).FirstOrDefaultAsync() ;

            if (category==null)
            {
                return Response<CategoryDto>.Fail("category not found",404);
            }
            return Response<CategoryDto>.Success(_mapper.Map<CategoryDto>(category),200);



        }

    }
}
