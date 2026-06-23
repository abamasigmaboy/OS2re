using System.Linq;  
using System.Threading.Tasks;  
using WpfApp1.Models;  

namespace WpfApp1.Services 
{
  
    public class ArrayCalculator
    {
        // Асинхронный метод 
       
        public async Task<CalculationResult> CalculateAsync(int[] numbers)
        {
            
            

            Task<int> taskMin = new Task<int>(() => numbers.Min());      
            Task<int> taskMax = new Task<int>(() => numbers.Max());     
            Task<double> taskAvg = new Task<double>(() => numbers.Average()); 
            Task<int> taskSum = new Task<int>(() => numbers.Sum());      

         
            // Массив содержит все 4 задачи разных типов
            Task[] tasks = new Task[] { taskMin, taskMax, taskAvg, taskSum };

           
            foreach (var task in tasks)
            {
                task.Start();  
            }

            
            
            await Task.WhenAll(tasks);

            
            
            return new CalculationResult
            {
                Min = taskMin.Result,      
                Max = taskMax.Result,      
                Average = taskAvg.Result,
                Sum = taskSum.Result       
            };
        }
    }
}