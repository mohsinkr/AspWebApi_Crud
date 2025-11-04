using AspWebApi_Crud.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;

namespace AspWebApi_Crud.Controllers
{
    public class CrudMVCController : Controller
    {
        // GET: CrudMVC

        HttpClient client = new HttpClient();
        public ActionResult Index()
        {

            List<Employee> emplist = new List<Employee>();
            client.BaseAddress = new Uri("http://localhost:60950/api/crudapi");
            var response = client.GetAsync("CrudApi");
            response.Wait();

            var test = response.Result;
            if (test.IsSuccessStatusCode)
            {
                var display = test.Content.ReadAsAsync<List<Employee>>();
                display.Wait();
                emplist = display.Result;
            }
            return View(emplist);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Employee emp)
        {
            client.BaseAddress = new Uri("http://localhost:60950/api/crudapi");
            var response = client.PostAsJsonAsync<Employee>("CrudApi", emp);
            response.Wait();

            var test = response.Result;
            if (test.IsSuccessStatusCode)
            {
                return RedirectToAction("index");
            }
            return View("Create");
        }

        public ActionResult Details(int id)
        {
            Employee e = null;

            client.BaseAddress = new Uri("http://localhost:60950/api/crudapi");
            var response = client.GetAsync("CrudApi?id=" + id.ToString());
            response.Wait();

            var test = response.Result;
            if (test.IsSuccessStatusCode)
            {
                var display = test.Content.ReadAsAsync<Employee>();
                display.Wait();
                e = display.Result;
            }

            return View(e);
        }

        public ActionResult Edit(int id)
        {
            Employee e = null;

            client.BaseAddress = new Uri("http://localhost:60950/api/crudapi");
            var response = client.GetAsync("CrudApi?id=" + id.ToString());
            response.Wait();

            var test = response.Result;
            if (test.IsSuccessStatusCode)
            {
                var display = test.Content.ReadAsAsync<Employee>();
                display.Wait();
                e = display.Result;
            }

            return View(e);
        }
        [HttpPost]
        public ActionResult Edit(Employee e)
        {
            client.BaseAddress = new Uri("http://localhost:60950/api/crudapi");
            var response = client.PutAsJsonAsync<Employee>("CrudApi", e);
            response.Wait();

            var test = response.Result;
            if (test.IsSuccessStatusCode)
            {
                return RedirectToAction("index");
            }
            return View("Edit");
        }

        public ActionResult Delete(int id)
        {
            Employee e = null;

            client.BaseAddress = new Uri("http://localhost:60950/api/crudapi");
            var response = client.GetAsync("CrudApi?id=" + id.ToString());
            response.Wait();

            var test = response.Result;
            if (test.IsSuccessStatusCode)
            {
                var display = test.Content.ReadAsAsync<Employee>();
                display.Wait();
                e = display.Result;
            }

            return View(e);
        }
        [HttpPost, ActionName("Delete")] 
        public ActionResult DeleteConfirmed(int id)
        {

            client.BaseAddress = new Uri("http://localhost:60950/api/crudapi");
            var response = client.DeleteAsync("CrudApi/" + id.ToString());
            response.Wait();

            var test = response.Result;
            if (test.IsSuccessStatusCode)
            {
                return RedirectToAction("index");
            }
            return View("Delete");
        }
    }
}