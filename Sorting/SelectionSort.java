
// Online Java Compiler
// Use this editor to write, compile and run your Java code online
import java.util.Scanner;

class SelectionSort {
    public static void main(String[] args) {
        int[] arr;
        int n;
        Scanner scanner = new Scanner(System.in);
        System.out.println("Enter the total number of values in the array");
        n = scanner.nextInt();
        arr = new int[n];
        for (int i = 0; i < n; i++) {
            arr[i] = scanner.nextInt();
        }
        for (int i = 0; i < arr.length; i++) {
            int smallestVariable = 9999;
            for (int j = i + 1; j < n; j++) {
                if (arr[j] < arr[i] && arr[j] < smallestVariable) {
                    smallestVariable = arr[j];
                }
            }
            int index = FindIndexofSmallest(arr, smallestVariable);
            if (index == -1) {
                continue; // No smaller element found, skip to next iteration
            }
            int temp = arr[i];
            arr[i] = smallestVariable;
            arr[index] = temp;
        }
        System.out.println("The value in the array after sorting");
        for (int i = 0; i < n; i++) {
            System.out.println(arr[i]);
        }
    }

    public static int FindIndexofSmallest(int[] arr, int smallestVariable) {
        for (int i = 0; i < arr.length; i++) {
            if (arr[i] == smallestVariable) {
                return i;
            }
        }
        return -1;
    }
}