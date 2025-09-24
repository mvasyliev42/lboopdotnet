using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp3.Models;

namespace WpfApp3.Data
{
    internal class ExpressionService
    {

        private readonly IServiceProvider _db;

        public ExpressionService(IServiceProvider db)
        {
            _db = db;
        }


        public void AddExpression(string expression, string result)
        {
            using (var scope = _db.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var entry = new ExpressionHistory
                {
                    Expression = expression,
                    Result = result,
                    CreatedAt = DateTime.Now
                };
                dbContext.Expressions.Add(entry);
                dbContext.SaveChanges();
            }
        }

        public List<ExpressionHistory> GetAllExpressions()
        {
            using (var scope = _db.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                return dbContext.Expressions.ToList();
            }
        }

        public bool DeleteExpression(int id)
        {
            using (var scope = _db.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var expression = dbContext.Expressions.FirstOrDefault(u => u.Id == id);

                if (expression != null)
                {
                    dbContext.Expressions.Remove(expression);
                    dbContext.SaveChanges();
                    return true;
                }
                return false;
            }
        }

    }
}
