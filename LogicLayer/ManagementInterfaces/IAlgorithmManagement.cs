using DomainLayer;
using DomainLayer.ClassModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.ManagementInterfaces
{
    public interface IAlgorithmManagement
    {
        List<OrderList> GetOrderHistoryByUserID(int userID);
        List<Product> RecommendProductsByUserHistory(int userID);
        
        List<Product> GetPurchasedProducts();
        List<Product> RecommendTopPurchasedProducts(int productID);
        List<Product> RecommendProductsByUserWishlist(int userID);
        Task<List<Product>> RecommendProductsByUserWishlistByCPU(int userID);
        List<Product> GetProductsWithSimilarName(string productName);
        Task<List<Product>> RecommendProductsByUserWishlistByGPU(int userID);
        Task<List<Product>> GetProductsWithSimilarGPU(string GPU);
        Task<List<Product>> GetProductsWithSimilarCPU(string CPU);


    }
}
