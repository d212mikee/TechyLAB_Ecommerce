using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using DataAccess.Respositories;
using DataAccess.TestRepo;
using DomainLayer;
using DomainLayer.Interfaces;
using LogicLayer.Management;
using LogicLayer.ManagementInterfaces;

namespace TestProject_TechyLAB
{
    [TestClass]
    public class UnitTest_Algorithm
    {
        private AlgorithmManagement algorithmManagement;
        private IOrderData orderData;
        private IStoreData storeData;

        

        [TestInitialize]
        public void Initialize()
        {
            
            storeData = new TestStore();
            orderData = new TestOrder();
            algorithmManagement = new AlgorithmManagement(orderData, storeData);
        }

        




    }
}
