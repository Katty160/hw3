using Shop.WebApi.Responses.Base;
using Microsoft.AspNetCore.Mvc;
using Shop.WebApi.Requests;
using Shop.WebApi.Responses;
using System.Diagnostics;
using Shop.WebApi.Services;

namespace Les10_11.Shop.WebApi.Controllers
{
    [ApiController]
    [Route("api/toys")]
    public class ToysController : ControllerBase
    {
        private readonly ToyService _service;

        public ToysController(ToyService service)
        {
            _service = service;
        }

        // ================= GET BY ID =================
        [HttpGet("{id}", Name = "GetToyById")]
        public async Task<IActionResult> GetToyById([FromRoute] int id)
        {
            var stopwatch = Stopwatch.StartNew();

            var toy = await _service.GetToyById(id);

            stopwatch.Stop();
            var elapsed = stopwatch.ElapsedMilliseconds;

            return Ok(new ResponseBase<ToyResponse>(toy, elapsed));
        }

        // ================= CREATE =================
        [HttpPost]
        public async Task<IActionResult> AddToy([FromBody] ToyRequest request)
        {
            var stopwatch = Stopwatch.StartNew();

            var toy = await _service.AddToy(request);

            stopwatch.Stop();
            var elapsed = stopwatch.ElapsedMilliseconds;

            var response = new ResponseBase<ToyResponse>(toy, elapsed);

            return CreatedAtRoute(nameof(GetToyById), new { id = toy.Id }, response);
        }
    }
}

