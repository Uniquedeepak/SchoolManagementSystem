using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Shared.Constants;

namespace SMS.API.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    [Route("api/master/transport-routes")]
    public class TransportRouteController : MasterController<TransportRoute, Guid>
    {
        public TransportRouteController(IUnitOfWork uow) : base(uow) { }
    }
}