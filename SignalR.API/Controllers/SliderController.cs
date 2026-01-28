using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalR.BusinessLayer.Abstract;
using SignalR.DtoLayer.SliderDto;
using SignalR.EntityLayer.Entites;
using SignalR.EntityLayer.Entities;

namespace SignalR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SliderController : ControllerBase
    {
        private readonly ISliderService _sliderService;
        private readonly IMapper _mapper;

		public SliderController(IMapper mapper, ISliderService sliderService)
		{
			_mapper = mapper;
			_sliderService = sliderService;
		}

		[HttpGet]
        public IActionResult SliderList()
        {
            var value = _mapper.Map<List<ResultSliderDto>>(_sliderService.TGetListAll());
            return Ok(value);
        }

        [HttpPost]
        public IActionResult CreateSlider(CreateSliderDto createSliderDto)
        {
			_sliderService.TAdd(new Slider()
            {
                Title1 = createSliderDto.Title1,
                Title2 = createSliderDto.Title2,
                Title3 = createSliderDto.Title3,
                Description1 = createSliderDto.Description1,
                Description2 = createSliderDto.Description2,
                Description3 = createSliderDto.Description3
			});
            return Ok("Ekleme işlemi başarılı");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteSlider(int id)
        {
            var value = _sliderService.TGetByID(id);
			_sliderService.TDelete(value);
            return Ok("Silme işlemi başarılı");
        }

        [HttpGet("{id}")]
        public IActionResult GetSlider(int id)
        {
            var values = _sliderService.TGetByID(id);
            return Ok(values);
        }

        [HttpPut]
        public IActionResult UpdateDiscount(UpdateSliderDto updateSliderDto)
        {
			_sliderService.TUpdate(new Slider()
            {
				Title1 = updateSliderDto.Title1,
				Title2 = updateSliderDto.Title2,
				Title3 = updateSliderDto.Title3,
				Description1 = updateSliderDto.Description1,
				Description2 = updateSliderDto.Description2,
				Description3 = updateSliderDto.Description3,
                SliderId = updateSliderDto.SliderId
			});
            return Ok("Güncelleme işlemi başarılı");
        }
    }
}
