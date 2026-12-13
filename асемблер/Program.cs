//1
.data
b dd 8
c dd 31
a dd 5
.data?
t dd ?
.code 
main proc
 mov eax, a
 sub eax, b
 imul eax, eax, 4
 sub eax, 1
 mov t, eax
 mov eax, c
 cdq
 mov ecx, 31
 idiv ecx
 add eax, a
 imul eax, b
 mov ebx, eax
 mov eax, t
 cdq
 idiv ebx
 ret
main endp
end

 //2
 .data
a dd 25
b dd 25
.code
main proc
begin_if:
mov eax, a
cmp eax, b
je do_if
jg end_if
mov eax, b
add eax, 5
mov ebx, a
cdq
idiv ebx
ret
do_if:
mov eax, -5
ret
end_if:
mov eax, b
sub eax, a
mov ebx, b
cdq
idiv ebx
ret
main endp
end

//3
.data
    numbers dword -11, 21, -44, 13, 26, 12, -19, 30
    i       dw 0
    d       dword -55
    c       dword 23
.code
main proc
    lea rbx, numbers
    mov i, 0
    mov eax, d
    cdq
    idiv c
    mov ecx, eax
    mov eax, 0
for_start:
    cmp i, 8
    jnl for_end
    movzx rsi, i
    mov edx, [rbx + rsi * 4]
    cmp edx, 0
    jl check_cond
    jmp inc_i
check:
    cmp edx, ecx
    jle action
    jmp next
action:
    mov edi, edx
    imul edx, edx
    imul edx, edi
    add eax, edx
next:
    inc i
    jmp loop_start
for_end:
    ret
main endp
end

//FPU
.data
    a       real8 10.0
    b       real8 2.0
    c       real8 62.0
    n1      real8 4.0
    n2      real8 31.0
    n3      real8 0.0

.code
main proc
    finit

    fld a
    fld b
    fmul n1
    fsubp st(1), st(0)
    fld1
    fsubp st(1), st(0)

    fld c
    fdiv n2
    fld a
    fmul b
    faddp st(1), st(0)

    fdivp st(1), st(0)
    fstp n3

    ret
main endp
end
