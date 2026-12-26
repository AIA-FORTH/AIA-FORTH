local function steps(n)
  local c = 0
  while n > 1 do
    if n % 2 == 0 then n = (n - n % 2) / 2 else n = 3 * n + 1 end
    c = c + 1
  end
  return c
end

function solve()
  local best, bn = -1, 1
  for i = 1, 2999 do
    local s = steps(i)
    if s > best then best, bn = s, i end
  end
  return bn
end

print(solve())
return solve()
