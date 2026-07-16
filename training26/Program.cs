namespace training26;

class Program {
   static void Main (string[] args) {
      int[] temperatures = new int[] { 30, 31, 29, 32, 28, 27, 30, 25 };
      int[] result = new int[temperatures.Length];
      for (int i = 0; i < temperatures.Length; i++) {
         if (temperatures[i] > temperatures[i + 1])
            result[i] = temperatures[i + 1];
         return;
      }
   }
}
