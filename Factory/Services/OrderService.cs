using Factory.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Factory.Models;
using Microsoft.EntityFrameworkCore;
using Factory.Factory;

namespace Factory.Services
{
    public class OrderService
    {
        private readonly AppDbContext Db;
        public OrderService()
        {
            Db=new AppDbContext();
        }


        public void placeOrder(int customerid,string customername,double ammount, string paymentMethod)
        {
            var customer=Ensurecustomer(customerid,customername);
            //credit.pay
            var Payment=PaymentFactory.Create(paymentMethod);
            string paymentResult = Payment.Pay(ammount);

            // Here YOU decide what to do with it:
            Console.WriteLine(paymentResult);

            Order order = new Order { 

                CustomerId = customer.CustomerId, 
                Amount = ammount, 
                PaymentMethod = paymentMethod 
            };
            Db.orders.Add(order);   
            Db.SaveChanges();
            Console.WriteLine($"Order with {order.OrderId} is Placed Successfully");


        }

        public Customer Ensurecustomer(int customerid, string customername)
        {
            var existing = Db.customers.Find(customerid);
            if (existing == null)
            {
                Console.Write("Enter email for new customer: ");
                string email = Console.ReadLine()!;
                var newCustomer = new Customer
                {
                    Name = customername,
                    Email = email
                };
                Db.customers.Add(newCustomer);  
                Db.SaveChanges();
                return newCustomer;

            }
            else
            {
                return existing;
            }
           
        }
    }
}
