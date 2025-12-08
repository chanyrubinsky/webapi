using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using MyUsers.Models;
using System.Security.Cryptography.X509Certificates;
using MyUsers.interfaces;

namespace MyUsers.Services;
public class UsersServices: IusersServices
{
        private List<User> list;
      public UsersServices( )
    {
        list = new List<User>
        {
            new User { Id = 87898798, Name = "chanyRubinsky" , Age=22,Gender="male"},

            new User { Id = 764755, Name = "aaa" ,Age=32,Gender="female" },

            new User { Id = 55555, Name = "bbb" ,Age=54,Gender="female" },

            new User { Id = 5555555, Name = "ccc" ,Age=44,Gender="male" } 
        }; 
        
    }

    
    public  List<User> Get()
    {
        return list;
    }

     public User find(int id)
    {
        return list.FirstOrDefault(p => p.Id == id);

    }

      public User Get(int id) => find(id);

       public User Create(User newUser)
    {
        var maxId = list.Max(p => p.Id);
        newUser.Id = maxId + 1;
        list.Add(newUser);
        return newUser;
    }

      public bool Update(int id, User newUser)
    {
        var User = find(id);
        if (User == null)
            return false;
        if (User.Id != newUser.Id)
            return false;

        var index = list.IndexOf(User);
        list[index] = newUser;

        return true;
    }
       public bool Delete(int id)
       {
        var User = find(id);
        if (User == null)
            return false;
        list.Remove(User);
        return true;
    
     }


}

 public static class UsersServicesExtension
    {
        public static void addUsersServices(this IServiceCollection services)
        {
         services.AddSingleton<IusersServices,UsersServices>();
                    
        }
    }