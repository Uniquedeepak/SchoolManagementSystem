using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Shared.Constants;

namespace SMS.API.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    [Route("api/master/fee-frequencies")]
    public class FeeFrequencyController : MasterController<FeeFrequency, int>
    {
        public FeeFrequencyController(IUnitOfWork uow) : base(uow) { }
    }
}
