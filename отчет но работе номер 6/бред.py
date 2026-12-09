def bubble_sort(arr):
    a = arr[:]                       # копия, чтобы не портить исходный список
    n = len(a)
    for i in range(n - 1):           # максимум n-1 проходов
        swapped = False
        for j in range(n - 1 - i):   # правый край уже отсортирован, туда не лезем
            if a[j] > a[j + 1]:      # соседи стоят не по порядку
                a[j], a[j + 1] = a[j + 1], a[j]  # меняем местами
                swapped = True
        print(f"после прохода {i + 1}: {a}")
        if not swapped:              # за проход не было обменов - список отсортирован
            break
    return a

data = [5, 1, 4, 2, 8]
print("исходный:", data)
print("результат:", bubble_sort(data))