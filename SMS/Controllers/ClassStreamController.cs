using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Shared.Constants;

namespace SMS.API.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    [Route("api/master/class-streams")]
    public class ClassStreamController : MasterController<ClassStream, Guid>
    {
        public ClassStreamController(IUnitOfWork uow) : base(uow) { }
    }
}
