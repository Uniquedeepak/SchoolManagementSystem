using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.Fee;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Shared.Constants;
using SMS.Shared.Models;

namespace SMS.API.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    [Route("api/master/concession-types")]
    public class ConcessionTypeController : MasterController<ConcessionType, Guid>
    {
        public ConcessionTypeController(IUnitOfWork uow) : base(uow) { }
    }
}