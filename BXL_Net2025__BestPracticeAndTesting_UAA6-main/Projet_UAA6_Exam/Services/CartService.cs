using Projet_UAA6_Exam.BusinessExceptions;
using Projet_UAA6_Exam.Models;

namespace Projet_UAA6_Exam.Services
{
    public class CartService
    {
        // liste des produits dans le panier
        private List<CartItem> _items = new List<CartItem>();

        // permet de lire les produits du panier
        public IReadOnlyList<CartItem> Items
        {
            get
            {
                return _items.AsReadOnly();
            }
        }

        // ajoute un produit avec une quantité
        public void AddProduct(Product product, int quantity)
        {
            // verif
            //
            //
            //
            //
            // des parametres
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (quantity <= 0)
                throw new ArgumentException("quantité incorrecte");

            // on regarde si le produit est deja dans le panier
            foreach (CartItem item in _items)
            {
                if (item.Product.Id == product.Id)
                {
                    // on ajoute juste la quantité
                    item.Quantity += quantity;
                    return;
                }
            }

            // sinon on ajoute un nouveau produit
            CartItem newItem = new CartItem
            {
                Product = product,
                Quantity = quantity
            };

            _items.Add(newItem);
        }

        // retire une quantité d'un produit
        public void RemoveProduct(Product product, int quantity)
        {
            // verif des parametres
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (quantity <= 0)
                throw new ArgumentException("quantité incorrecte");

            // on cherche le produit dans le panier
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Product.Id == product.Id)
                {
                    // si on retire trop on supprime le produit
                    if (quantity >= _items[i].Quantity)
                    {
                        _items.RemoveAt(i);
                    }
                    else
                    {
                        // sinon on diminue la quantité
                        _items[i].Quantity -= quantity;
                    }
                    return;
                }
            }

            // produit pas trouvé
            throw new ProductNotFoundException();
        }

        // calcule le prix total du panier
        public double GetTotalPrice()
        {
            double total = 0;

            // on additionne tous les prix
            foreach (CartItem item in _items)
            {
                total += item.Product.Price * item.Quantity;
            }

            return total;
        }
    }
}
