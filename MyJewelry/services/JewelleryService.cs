using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using MyJewelry.Models;
using System.Security.Cryptography.X509Certificates;
using MyJewelry.interfaces;
namespace MyJewelry.Services;
public class JewelleryService : IjewellryService
{
         private List<Jewellery> list;
      public JewelleryService( )
    {
        list = new List<Jewellery>
        {
            new Jewellery { Id = 0, Name = "pearl necklace" , Type="Pnina",Price=200,Category="Chain"},

            new Jewellery { Id = 1, Name = "bracelet" , Type="Gold",Price=1000,Category="bracelet"},

            new Jewellery { Id = 2, Name = "earrings" , Type="Silver",Price=10000,Category="earrings"},

            new Jewellery { Id = 3, Name = "Diamond ring" , Type="Rhodium",Price=5000,Category="Ring"} 
        }; 
        
    }

    
    public  List<Jewellery> Get()
    {
        return list;
    }

     public Jewellery find(int id)
    {
        return list.FirstOrDefault(p => p.Id == id);

    }

      public Jewellery Get(int id) => find(id);

       public Jewellery Create(Jewellery newJewllery)
    {
        var maxId = list.Max(p => p.Id);
        newJewllery.Id = maxId + 1;
        list.Add(newJewllery);
        return newJewllery;
    }

      public bool Update(int id, Jewellery newJewllery)
    {
        var jewellery = find(id);
        if (jewellery == null)
            return false;
        if (jewellery.Id != newJewllery.Id)
            return false;

        var index = list.IndexOf(jewellery);
        list[index] = newJewllery;

        return true;
    }
       public bool Delete(int id)
       {
        var jewellery = find(id);
        if (jewellery == null)
            return false;
        list.Remove(jewellery);
        return true;
    
     }


}

 public static class JewelleryServiceExtension
    {
        public static void addJewelleryService(this IServiceCollection services)
        {
         services.AddSingleton<IjewellryService,JewelleryService>();
                    
        }
    }