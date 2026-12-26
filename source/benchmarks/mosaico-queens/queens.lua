-- Q8: eight queens, all 92 solutions. The same method as queens.fs.
local system = require("system")
local q, sol = { 0, 0, 0, 0, 0, 0, 0, 0 }, 0
local function safe(r, c)
    for i = 0, r - 1 do
        local d = math.abs(q[i + 1] - c)
        if d == 0 or d == r - i then return false end
    end
    return true
end
local function found() sol = sol + 1 end
local function try(r)
    if r == 8 then found() return end
    for c = 0, 7 do
        if safe(r, c) then q[r + 1] = c try(r + 1) end
    end
end
local function solve() sol = 0 try(0) end
local n = args and args.n or 1
for k = 1, (args and args.times or 1) do
    local t = system.millis()
    for _ = 1, n do solve() end
    print(string.format("RES %d %d", system.millis() - t, sol))
end
