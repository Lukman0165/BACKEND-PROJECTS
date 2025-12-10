using Microsoft.AspNetCore.Mvc;
using StringAnalyzerApi.Services;
using StringAnalyzerApi.Models;

namespace StringAnalyzerApi.Controllers
{
    [ApiController]
    [Route("strings")]
    public class StringsController : ControllerBase
    {
        private readonly StringStorage _storage;
        private readonly StringAnalysisService _analysis;

        public StringsController(StringStorage storage, StringAnalysisService analysis)
        {
            _storage = storage;
            _analysis = analysis;
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateStringRequest body)
        {
            if (body == null || string.IsNullOrWhiteSpace(body.Value))
                return BadRequest("Missing 'value' field");

            var value = body.Value;

            var record = _analysis.Analyze(value);

            if (_storage.Exists(record.Id))
                return Conflict("String already exists");

            _storage.Save(record);
            return Created("", record);
        }

        [HttpGet("{value}")]
        public IActionResult GetOne(string value)
        {
            var hash = _analysis.Analyze(value).Id;
            var record = _storage.Get(hash);

            return record == null ? NotFound() : Ok(record);
        }

        [HttpDelete("{value}")]
        public IActionResult Delete(string value)
        {
            var hash = _analysis.Analyze(value).Id;

            bool removed = _storage.Delete(hash);
            return removed ? NoContent() : NotFound();
        }
    }

    public class CreateStringRequest
    {
        public string? Value { get; set; }
    }
}