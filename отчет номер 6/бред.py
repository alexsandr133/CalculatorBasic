import random
import time

# ---------- ПУЗЫРЁК ----------
def bubble_sort(a):
    """Возвращает (отсортированный список, сравнения, обмены)."""
    arr = a.copy()                  # не портим исходный массив
    n = len(arr)
    comparisons = 0
    swaps = 0

    for i in range(n - 1):
        swapped = False
        for j in range(n - 1 - i):
            comparisons += 1
            if arr[j] > arr[j + 1]:
                arr[j], arr[j + 1] = arr[j + 1], arr[j]
                swaps += 1
                swapped = True
        print(f"после прохода {i + 1}: {arr}")   # ОДИН раз за проход
        if not swapped:
            break

    return arr, comparisons, swaps


# ---------- ПРОВЕРКА ----------
random.seed(42)
data = [35936, 17451, 29702, 6141, 32390, 19292, 21053, 20695, 32351, 20834]

print("Исходный:  ", data)
result, comps, swaps = bubble_sort(data)
print("Результат: ", result)
print("Эталон:    ", sorted(data))
print("Совпадает: ", result == sorted(data))
print(f"Сравнений: {comps}, обменов: {swaps}")