using API.Application.Features.CashTransactions.Commands;
using API.Application.Features.CashTransactions.Queries;
using API.Domain.Entities;
using API.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Presentation.Features.CashTransactions
{
    [ApiController]
    [Route("[controller]")]
    public class TransactionController : ControllerBase
    {
        public readonly IMediator _mediator;

        private readonly ILogger<TransactionController> _logger;

        public TransactionController(ILogger<TransactionController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpGet("{id}", Name = "GetCashTransactionById")]
        public async Task<ActionResult<CashTransaction>> GetCashTransactionById(Guid id)
        {
            var cashTransaction = await _mediator.Send(new GetCashTransactionByIdQuery { Id = id });

            if (cashTransaction == null)
            {
                return NotFound();
            }

            return Ok(cashTransaction);
        }

        [HttpGet("page/{page}", Name = "GetPagedCashTransactions")]
        public async Task<ActionResult> GetPagedCashTransactions(int page, [FromQuery] int pageSize = 10)
        {
            var cashTransactionsPage = await _mediator.Send(new GetCashTransactionsPageQuery { Page = page, PageSize = pageSize});

            if (cashTransactionsPage == null)
            {
                return NotFound();
            }

            return Ok(cashTransactionsPage);
        }

        [HttpPost(Name = "AddCashTransaction")]
        public async Task<ActionResult> AddCashTransaction([FromBody] CreateCashTransactionRequest request)
        {
            if (Enum.TryParse(request.Type, out CashTransactionType transactionType)) {

                var cashTransactionId = await _mediator.Send(new CreateCashTransactionCommand { Type = transactionType, Value = request.Value });

                if (cashTransactionId == Guid.Empty)
                {
                    return BadRequest("Error creating cash transaction");
                }
                
                return Ok(cashTransactionId);
            } 
            else
            {
                return BadRequest("Error parsing transaction type");
            }
        }
    }
}
