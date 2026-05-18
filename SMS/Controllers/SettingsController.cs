using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;

namespace SMS.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/master/app-settings")]
    [ApiController]
    public class SettingsController : MasterController<AppSetting, Guid>
    {
        public SettingsController(IUnitOfWork uow) : base(uow) { }
    }
}