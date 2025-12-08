using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using MyUsers.Models;
using MyUsers.Services;
using MyUsers.interfaces;
namespace MyUsers.Controllers{

[ApiController]
[Route("[controller]")]

public class UsersController : ControllerBase
{
   IusersServices UsersServices;
    public UsersController(IusersServices UsersServices)
    {
        this.UsersServices = UsersServices;
    }

    
    [HttpGet()]
    public ActionResult<IEnumerable<User>> Get()
    {
        return UsersServices.Get();
    }

     [HttpGet("{id}")]
    public ActionResult<User> Get(int id)
    {
        var User = UsersServices.Get(id);
        if (User == null)
            return NotFound();
        return User;
    }

    [HttpPost]
    public ActionResult Create(User newUser)
    {
        var postUsers = UsersServices.Create(newUser);
        return CreatedAtAction(nameof(Create), new { id = postUsers.Id });
    }

     [HttpPut("{id}")]
    public ActionResult Update(int id, User newUser)
    {
        var User = UsersServices.find(id);
        if (User == null)
            return NotFound();
        if (User.Id != newUser.Id)
            return BadRequest();
            UsersServices.Update(id,newUser);

        return NoContent();
    }

    
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        UsersServices.Delete(id);
        return NoContent();
    }

}}