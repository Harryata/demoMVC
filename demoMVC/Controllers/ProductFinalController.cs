using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using demoMVC.Models;

namespace demoMVC.Controllers
{
    public class ProductFinalController : Controller
    {
        private List<ProductModel> GetProducts()
        {
            if (Session["products"] == null)
            {
                List<ProductModel> products = new List<ProductModel>();

                products.Add(new ProductModel { Id = 1, Name = "Laptop", Price = 999.99m });
                products.Add(new ProductModel { Id = 2, Name = "Smartphone", Price = 499.99m });
                products.Add(new ProductModel { Id = 3, Name = "Tablet", Price = 299.99m });

                Session["products"] = products;
            }

            return (List<ProductModel>)Session["products"];
        }

        // GET: ProductFinal
        public ActionResult Index()
        {
            List<ProductModel> products = GetProducts();
            return View(products);
        }

        // GET: ProductFinal/Details/5
        public ActionResult Details(int id)
        {
            List<ProductModel> products = GetProducts();

            ProductModel product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }

        // GET: ProductFinal/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProductFinal/Create
        [HttpPost]
        public ActionResult Create(ProductModel model)
        {
            try
            {
                List<ProductModel> products = GetProducts();

                if (products.Any())
                {
                    model.Id = products.Max(p => p.Id) + 1;
                }
                else
                {
                    model.Id = 1;
                }

                products.Add(model);

                Session["products"] = products;

                return RedirectToAction("Index");
            }
            catch
            {
                return View(model);
            }
        }

        // GET: ProductFinal/Edit/5
        public ActionResult Edit(int id)
        {
            List<ProductModel> products = GetProducts();

            ProductModel product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }

        // POST: ProductFinal/Edit/5
        [HttpPost]
        public ActionResult Edit(ProductModel model)
        {
            try
            {
                List<ProductModel> products = GetProducts();

                ProductModel product = products.FirstOrDefault(p => p.Id == model.Id);

                if (product == null)
                {
                    return HttpNotFound();
                }

                product.Name = model.Name;
                product.Price = model.Price;

                Session["products"] = products;

                return RedirectToAction("Index");
            }
            catch
            {
                return View(model);
            }
        }

        // GET: ProductFinal/Delete/5
        public ActionResult Delete(int id)
        {
            List<ProductModel> products = GetProducts();

            ProductModel product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }

        // POST: ProductFinal/Delete/5
        [HttpPost]
        [ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                List<ProductModel> products = GetProducts();

                ProductModel product = products.FirstOrDefault(p => p.Id == id);

                if (product == null)
                {
                    return HttpNotFound();
                }

                products.Remove(product);

                Session["products"] = products;

                return RedirectToAction("Index");
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }
    }
}