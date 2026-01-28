using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SingnalR.WebUI.Dtos.BasketDtos;
using SingnalR.WebUI.Dtos.ProductDtos;
using System.Net.Http;
using System.Text;

namespace SingnalR.WebUI.Controllers
{
    public class MenuController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public MenuController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index(int id)
        {
            ViewBag.v     = id; 
            //TempData["x"] = id;

            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7075/api/Product/ProductListWithCategory");
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultProductDto>>(jsonData);
            return View(values);
        }


        [HttpPost]
        public async Task<IActionResult> AddBasket(int id, int menuTableId)
        {
            if(menuTableId == 0)
            {
                return BadRequest("Masa Id 0 Döndü");
            }

            CreateBasketDto createBasketDto = new CreateBasketDto
            {
                ProductId   = id,
                MenuTableId = menuTableId //Gelen Menutableıd burada kullanılıyor
            };
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createBasketDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("https://localhost:7075/api/Basket", stringContent);

            var client2 = _httpClientFactory.CreateClient();
            //var jsonData = JsonConvert.SerializeObject(updateCategoryDto);
            //StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            await client2.GetAsync("https://localhost:7075/api/MenuTables/ChangeMenuTableStatusToFalse?id=" + menuTableId);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return Json(createBasketDto);
        }
    }
    
}
