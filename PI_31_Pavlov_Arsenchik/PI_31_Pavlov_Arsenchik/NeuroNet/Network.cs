using System.Runtime.Remoting;

namespace PI_31_Pavlolv_arsenchik.NeuroNet
{
    class Network 
    {
        //поля 
        private InputLayer input_layer = null;
        private HiddenLayer hidden_layer1 = new HiddenLayer(70, 15, NeuronType.Hidden, nameof(hidden_layer1));
        private HiddenLayer hidden_layer2 = new HiddenLayer(34, 70, NeuronType.Hidden, nameof(hidden_layer2));
        private OutputLayer output_layer = new OutputLayer(10, 34, NeuronType.Hidden, nameof(output_layer));

        private double[] fact = new double[10]; //массив фактического выхода сети
        private double[] e_error_avr; //среднее занчение энергии ошибки эпохи обучения

        //свойства
        public double[] Fact { get => fact; }
        public double[] E_error_avr { get => e_error_avr; set => e_error_avr = value; }

        //конструктор
        public Network() { }

        //прямой проход сети
        public void ForwardPass(double[] netInput)
        {
            hidden_layer1.Data=netInput;
            hidden_layer1.Recognize(null, hidden_layer2);
            hidden_layer2.Recognize(null, output_layer);
            output_layer.Recognize(this, null);
        }

        //обучение
        public void Train(Network net) //backpropagation method
        {
            input_layer = new InputLayer(NetworkMode.Train); //инициал-ия вход слоя для форми-ния множества обучщающих образов
            int epoches = 50; //количество эпох обучения (не меньше 10)
            double tmpSumError; //временная переменная суммы ошибок
            double[] errors; //вктор сигнала ошибки выходного слоя
            double[] temp_gsums1; //векстор градиента 1го скрыт слоя
            double[] temp_gsums2; //векстор градиента 2го скрыт слоя

            e_error_avr = new double[epoches];
            for (int k = 0; k < epoches; k++) //перебор эпох обучения
            {
                e_error_avr[k] = 0; //в начале эпохи значение сред. энергии ошибки = 0
                input_layer.Shuffling_Array_Rows(input_layer.Trainset);
                for(int i = 0; i < input_layer.Trainset.GetLength(0); i++)
                {
                    double[] tmpTrain = new double[15]; //обучающий образ
                    for(int j=0;j<tmpTrain.Length; j++)
                        tmpTrain[j]=input_layer.Trainset[i,j+1];

                    //прямой проход обучающего образа
                    ForwardPass(tmpTrain);

                    //вычисление ошибки итерации
                    tmpSumError = 0; //
                    errors = new double[fact.Length];
                    for(int x = 0; x < errors.Length; x++)
                    {
                        if (x == input_layer.Trainset[i, 0]) //если номер выходного сигнала совпадает с желаемым ответом
                            errors[x] = 1.0 - fact[x];
                        else
                            errors[x] = -fact[x];
                        tmpSumError += errors[x] * errors[x] / 2;
                    }
                    e_error_avr[k] += tmpSumError / errors.Length;

                    temp_gsums2 = output_layer.BackwardPass(errors);
                    temp_gsums1 = hidden_layer2.BackwardPass(temp_gsums2);
                    hidden_layer1.BackwardPass(temp_gsums1);
                }
                e_error_avr[k] /= input_layer.Trainset.GetLength(0);
            }
            input_layer = null; //обнуление входного слоя

            //записть скорректированных весов в "память"
            hidden_layer1.WeightInitialize(MemoryMode.SET, nameof(hidden_layer1) +"_memory.csv");
            hidden_layer2.WeightInitialize(MemoryMode.SET, nameof(hidden_layer2) + "_memory.csv");
            output_layer.WeightInitialize(MemoryMode.SET, nameof(output_layer) + "_memory.csv");

        }
    }
}
