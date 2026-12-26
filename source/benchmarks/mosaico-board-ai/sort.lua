function solve()
  local a = {}
  local x = 1
  for i = 0, 199 do
    x = (x * 1103 + 12345) % 65536
    a[i] = x
  end
  for i = 1, 199 do
    local v = a[i]
    local j = i - 1
    while j >= 0 and a[j] > v do
      a[j + 1] = a[j]
      j = j - 1
    end
    a[j + 1] = v
  end
  return a[100]
end
print(solve())
return solve()
