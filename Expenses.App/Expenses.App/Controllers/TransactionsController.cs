using Expenses.App.Data;
using Expenses.App.Dto;
using Expenses.App.Dtos;
using Expenses.App.Models;
using Expenses.App.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Expenses.App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowAll")]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ITransactionsService _service;
        
        public TransactionsController(ITransactionsService service)
        {
            _service = service;
        }

        [HttpGet("All")]
        public IActionResult GetAll()
        {
            var nameIdentifierClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(nameIdentifierClaim))
            {
                return BadRequest("Could not get the user ID");
            }
            if (!int.TryParse(nameIdentifierClaim, out int userId))
            {
                return BadRequest();
            }
            var allTransaction = _service.GetAll(userId);
            return Ok(allTransaction);
        }

        [HttpGet("Details/{id}")]
        public IActionResult Get(int id)
        {
            var transaction =_service.GetById(id);
            if (transaction == null)
            {
                return NotFound();
            }

            return Ok(transaction);
        }


        [HttpPost("Create")]
        public IActionResult CreateTransaction([FromBody] PostTransactionDto payload)
        {
            var nameIdentifierClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if(string.IsNullOrEmpty(nameIdentifierClaim))
            {
                return BadRequest("Could not get the user ID");
            }
            if(!int.TryParse(nameIdentifierClaim, out int userId))
            {
                return BadRequest();
            }
            var newTransaction = _service.Add(payload, userId);
           
            return Ok(newTransaction);
        }

        [HttpPut("Update/{id}")]
        public IActionResult UpdateTransaction(int id, [FromBody] PutTransactionDto payload)
        {
            var transactionDb = _service.Update(id,payload);
            if (transactionDb == null)
            {
                return NotFound();
            }

            return Ok(transactionDb);
        }

        [HttpDelete("Delete/{id}")]
        public IActionResult DeleteTransaction(int id) 
        {
             _service.Delete(id);

            return Ok();
        }
    }
}
