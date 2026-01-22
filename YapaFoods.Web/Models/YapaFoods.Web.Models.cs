using YapaFoodsF.Models;

namespace YapaFoods.Web.Models
{
    public class AdminViewModel
    {
        public IEnumerable<Local> Locales { get; set; }
        public IEnumerable<Usuario> Usuarios { get; set; }
    }
}