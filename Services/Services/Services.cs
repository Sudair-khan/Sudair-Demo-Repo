using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using DAL;
using Services.ISeervices;

namespace Services.Services
{
    public  class Services : Iservices
    {
        public async Task<bool> add(ServiceModel md)
        {
            return await ServiceDAL.add(md);
        }
        public async Task<bool> update(ServiceModel md)
        {
            return await ServiceDAL.update(md);
        }

        public async Task<bool> delete(int id)
        {
            return await ServiceDAL.delete(id);
        }
        public async Task<List<ServiceModel>> Get()
        {
            return await ServiceDAL.Get();
        }

    }
}
