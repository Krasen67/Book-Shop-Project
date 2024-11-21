using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LogicLayer.Algorithm;
using System.Security.Claims;
using LogicLayer.Managers;
using EntityClassesLayer;

namespace WebApplication.Pages
{
    public class IndexModel : PageModel
    {
        private readonly UserManager userManager;
        private readonly OrderManager orderManager;
        private readonly ProductManager productManager;
        private readonly ILogger<IndexModel> _logger;

        public List<Product> recommendedProducts { get; set; }
        public List<Product> top5Books { get; set; }
        public List<Product> top5AudioBooks { get; set; }
        public IndexModel(ILogger<IndexModel> logger,UserManager userManager,OrderManager orderManager,ProductManager productManager)
        {
            _logger = logger;
            this.userManager = userManager;
            this.orderManager = orderManager;
            this.productManager = productManager;
            recommendedProducts= new List<Product>();   
            top5Books= new List<Product>();
            top5AudioBooks= new List<Product>();
        }

        public void OnGet()
        {
            if (User.IsInRole("User"))
            {
                var userIdClaim = User.FindFirstValue("ID");
                int userID = int.Parse(userIdClaim);

                User user = userManager.GetUserById(userID);

                RecommendationAlgorithmHelper recommendationAlgorithmHelper = new RecommendationAlgorithmHelper(userManager, orderManager);
                RecommendationAlgorithm recommendationAlgorithm = new RecommendationAlgorithm(recommendationAlgorithmHelper,user,productManager);
                recommendedProducts = recommendationAlgorithm.GetRecommendedBooks();
            }
            top5Books = productManager.GetTop5PopularBooks();
            top5AudioBooks = productManager.GetTop5PopularAudioBooks();
        }

    }
}
