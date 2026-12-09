using static System.Math;

namespace PI_31_Pavlolv_arsenchik.NeuroNet
{
    class Neuron
    {
        // поля
        private NeuronType type; // тип нейрона
        private double[] weights; // веса
        private double[] inputs; // входные данные нейрона
        private double output; // выход
        private double derivative; // производная

        // константа функции активации Leaky ReLU
        private const double Alpha = 0.01;

        // свойства
        public double[] Weights { get => weights; set => weights = value; }
        public double[] Inputs { get => inputs; set => inputs = value; }
        public double Output { get => output; }
        public double Derivative { get => derivative; }

        // конструктор
        public Neuron(double[] memoryWeights, NeuronType typeNeuron)
        {
            type = typeNeuron;
            weights = memoryWeights;
        }

        // метод активации нейрона
        public void Activator(double[] i)
        {
            inputs = i; // сохраняем входные данные
            double sum = weights[0]; // начинаем со смещения (порога)

            // умножаем входы на соответствующие веса
            for (int j = 0; j < inputs.Length; j++)
            {
                sum += inputs[j] * weights[j + 1];
            }

            // выбираем логику в зависимости от типа нейрона
            switch (type)
            {
                case NeuronType.Hidden: // скрытый слой — Leaky ReLU
                    output = LeakyRelu(sum);
                    derivative = LeakyReluDerivative(sum);
                    break;

                case NeuronType.Output: // выходной слой (например, Softmax или та же Leaky ReLU)
                    output = LeakyRelu(sum);
                    derivative = LeakyReluDerivative(sum);
                    break;
            }
        }

        // функция активации Leaky ReLU
        private double LeakyRelu(double x)
        {
            return x > 0 ? x : Alpha * x;
        }

        // производная функции активации Leaky ReLU (для обучения)
        private double LeakyReluDerivative(double x)
        {
            return x > 0 ? 1.0 : Alpha;
        }
    }
}
