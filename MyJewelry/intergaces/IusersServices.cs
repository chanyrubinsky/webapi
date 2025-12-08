using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using MyUsers.Models;
using MyUsers.Services;

namespace MyUsers.interfaces{

public interface IusersServices
{
    
    public List<User> Get();
    
      

    public User Get(int id);
   

    public User Create(User newUser);
    

    
    public bool Update(int id, User newUser);
   
    
  
    public bool Delete(int id);
  public User find(int id);

}}

