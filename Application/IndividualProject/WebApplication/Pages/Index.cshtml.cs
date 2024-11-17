using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LogicLayer.Algorithm;
using System.Security.Claims;
using LogicLayer.Managers;
using EntityClassesLayer;

namespace WebApplication.Pages
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly UserManager userManager;
        private readonly OrderManager orderManager;
        private readonly ProductManager productManager;
        private readonly ILogger<IndexModel> _logger;

        public List<Product> RecommendedProducts { get; set; }
        public IndexModel(ILogger<IndexModel> logger,UserManager userManager,OrderManager orderManager,ProductManager productManager)
        {
            _logger = logger;
            this.userManager = userManager;
            this.orderManager = orderManager;
            this.productManager = productManager;
        }

        public void OnGet()
        {
            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            User user=userManager.GetUserById(userID);

            RecommendationAlgorithm recommendationAlgorithm = new RecommendationAlgorithm(user,userManager,orderManager,productManager);
            RecommendedProducts=recommendationAlgorithm.GetRecommentedBooks();
        }

    }
}
