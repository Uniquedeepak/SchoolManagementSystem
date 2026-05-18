using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Shared.Constants;

namespace SMS.API.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    [Route("api/master/fee-types")]
    public class FeeTypeController : MasterController<FeeType, Guid>
    {
        public FeeTypeController(IUnitOfWork uow) : base(uow) { }
    }
}
