using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using MyJewelry.Models;
using MyJewelry.Services;
using MyJewelry.interfaces;
namespace MyJewelry.Controllers{

[ApiController]
[Route("[controller]")]

public class JewelleryController : ControllerBase
{
   IjewellryService JewelleryService;
    public JewelleryController(IjewellryService JewelleryService)
    {
        this.JewelleryService = JewelleryService;
    }

    
    [HttpGet()]
    public ActionResult<IEnumerable<Jewellery>> Get()
    {
        return JewelleryService.Get();
    }

     [HttpGet("{id}")]
    public ActionResult<Jewellery> Get(int id)
    {
        var jewellery = JewelleryService.Get(id);
        if (jewellery == null)
            return NotFound();
        return jewellery;
    }

    [HttpPost]
    public ActionResult Create(Jewellery newJewllery)
    {
        var postJewellery = JewelleryService.Create(newJewllery);
        return CreatedAtAction(nameof(Create), new { id = postJewellery.Id });
    }

     [HttpPut("{id}")]
    public ActionResult Update(int id, Jewellery newJewllery)
    {
        var jewellery = JewelleryService.find(id);
        if (jewellery == null)
            return NotFound();
        if (jewellery.Id != newJewllery.Id)
            return BadRequest();
            JewelleryService.Update(id,newJewllery);

        return NoContent();
    }

    
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        JewelleryService.Delete(id);
        return NoContent();
    }

}}