using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using MyJewelry.Models;
using MyJewelry.Services;

namespace MyJewelry.interfaces{

public interface IjewellryService
{
    
    public List<Jewellery> Get();
    
      

    public Jewellery Get(int id);
   

    public Jewellery Create(Jewellery newJewllery);
    

    
    public bool Update(int id, Jewellery newJewllery);
   
    
  
    public bool Delete(int id);
  public Jewellery find(int id);

}}

