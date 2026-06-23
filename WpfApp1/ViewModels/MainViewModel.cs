using System.ComponentModel;  
using System.Runtime.CompilerServices; 
using System.Threading.Tasks;  
using System.Windows.Input;  
using WpfApp1.Models;  
using WpfApp1.Services;  

namespace WpfApp1.ViewModels  
{
    
    public class MainViewModel : INotifyPropertyChanged
    {
       
        private readonly ArrayCalculator _calculator;

        
        private int _min;        
        private int _max;        
        private double _average; 
        private int _sum;        
        private string _status = "Готово";  
        private bool _isCalculating;  

        
        public MainViewModel()
        {
          
            _calculator = new ArrayCalculator();

           
            CalculateCommand = new RelayCommand(
                async () => await CalculateAsync(),  
                () => !IsCalculating  
            );

            GenerateCommand = new RelayCommand(GenerateArray); 
        }

       
        public string ArrayInput { get; set; } = "5 12 3 8 1 9 4 7 2 10";

        
        public int Min
        {
            get => _min;  
            set
            {
                _min = value; 
                OnPropertyChanged();  
            }
        }


        public int Max
        {
            get => _max;
            set
            {
                _max = value;
                OnPropertyChanged();
            }
        }

        
        public double Average
        {
            get => _average;
            set
            {
                _average = value;
                OnPropertyChanged();
            }
        }

      
        public int Sum
        {
            get => _sum;
            set
            {
                _sum = value;
                OnPropertyChanged();
            }
        }

        
        public string Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged();
            }
        }

        
        public bool IsCalculating
        {
            get => _isCalculating;
            set
            {
                _isCalculating = value;
                OnPropertyChanged();
              
                ((RelayCommand)CalculateCommand).RaiseCanExecuteChanged();
            }
        }

        
        public ICommand CalculateCommand { get; }  
        public ICommand GenerateCommand { get; }  

        // Асинхронный метод вычислений
        private async Task CalculateAsync()
        {
            
            int[] numbers;

            try
            {
               
                numbers = ArrayInput
                    .Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)  
                    .ToArray();  
            }
            catch
            {
               
                Status = "Ошибка: введите корректные числа";
                return;
            }

            
            if (numbers.Length == 0)
            {
                Status = "Ошибка: массив пуст";
                return;
            }

           
            IsCalculating = true;
            Status = "Вычисление...";

           
            CalculationResult result = await _calculator.CalculateAsync(numbers);

            
            Min = result.Min;
            Max = result.Max;
            Average = result.Average;
            Sum = result.Sum;

            
            Status = $"Вычислено по массиву из {numbers.Length} элементов";
            IsCalculating = false;  
        }

  
        private void GenerateArray()
        {
            Random random = new Random();  
            int[] numbers = new int[20];  

            // Заполняем случайными числами
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(1, 100);
            }

            
            ArrayInput = string.Join(" ", numbers);
            OnPropertyChanged(nameof(ArrayInput));  
        }

        
        public event PropertyChangedEventHandler? PropertyChanged;

        // Метод вызова события
        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;      
        private readonly Func<bool>? _canExecute; 

       
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

       
        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

       
        public void Execute(object? parameter) => _execute();

        public event EventHandler? CanExecuteChanged;

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}