using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services;
using Entities;
namespace Services.ISeervices
{
   public interface Iservices 
    {
        Task<bool> add(ServiceModel md);
        Task<bool> update(ServiceModel md);
        Task<bool> delete(int id);
        Task<List<ServiceModel>> Get();

  
    }
}
