using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using MyJewelry.Models;
using MyJewelry.Services;

namespace MyJewelry.Controllers{

[ApiController]
[Route("[controller]")]

public class JewelleryController : ControllerBase
{
    private JewelleryService service;

    public JewelleryController()
    {
        service = new JewelleryService();
    }

    
    [HttpGet()]
    public ActionResult<IEnumerable<Jewellery>> Get()
    {
        return service.Get();
    }

     [HttpGet("{id}")]
    public ActionResult<Jewellery> Get(int id)
    {
        var jewellery = service.Get(id);
        if (jewellery == null)
            return NotFound();
        return jewellery;
    }

    [HttpPost]
    public ActionResult Create(Jewellery newJewllery)
    {
        var postJewellery = service.Create(newJewllery);
        return CreatedAtAction(nameof(Create), new { id = postJewellery.Id });
    }

     [HttpPut("{id}")]
    public ActionResult Update(int id, Jewellery newJewllery)
    {
        var jewellery = service.find(id);
        if (jewellery == null)
            return NotFound();
        if (jewellery.Id != newJewllery.Id)
            return BadRequest();
            service.Update(id,newJewllery);

        return NoContent();
    }

    
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }

}}