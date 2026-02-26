using CarApi.Controllers.Model;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace CarApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DetailsController : ControllerBase
    {
        private static readonly List<Details> detailsList = new List<Details>();

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(detailsList);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            Details foundDetail = null;
            foreach (Details d in detailsList)
            {
                if (d.Id == id)
                {
                    foundDetail = d;
                    break;
                }
            }

            if (foundDetail != null)
            {
                return Ok(foundDetail);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        public IActionResult Create(Details detail)
        {
            detailsList.Add(detail);
            return CreatedAtAction(nameof(Get), new { id = detail.Id }, detail);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Details updatedDetail)
        {
            Details existingDetail = null;

            foreach (Details d in detailsList)
            {
                if (d.Id == id)
                {
                    existingDetail = d;
                    break;
                }
            }

            if (existingDetail == null)
            {
                return NotFound();
            }
            existingDetail.Type = updatedDetail.Type;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            Details detailToRemove = null;

            foreach (Details d in detailsList)
            {
                if (d.Id == id)
                {
                    detailToRemove = d;
                    break;
                }
            }

            if (detailToRemove == null)
            {
                return NotFound();
            }

            detailsList.Remove(detailToRemove);
            return NoContent();
        }
    }
}
