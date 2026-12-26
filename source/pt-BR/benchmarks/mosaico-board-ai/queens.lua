local col, n = {}, 8

local function ok(r, c)
  for i = 1, r - 1 do
    local ci = col[i]
    if ci == c or ci - i == c - r or ci + i == c + r then return false end
  end
  return true
end

local function place(r)
  if r > n then return 1 end
  local total = 0
  for c = 0, n - 1 do
    if ok(r, c) then
      col[r] = c
      total = total + place(r + 1)
    end
  end
  return total
end

function solve()
  col = {}
  return place(1)
end

print(solve())
