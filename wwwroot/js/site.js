// Şifre göster / gizle  (butona class="toggle-pwd" data-target="inputId" ver)
document.querySelectorAll('.toggle-pwd').forEach(btn => {
    btn.addEventListener('click', () => {
        const input = document.getElementById(btn.dataset.target);
        const icon = btn.querySelector('i');
        const goster = input.type === 'password';
        input.type = goster ? 'text' : 'password';
        icon.classList.toggle('bi-eye', !goster);
        icon.classList.toggle('bi-eye-slash', goster);
    });
});

// 6 haneli kod kutuları: rakam girince sonrakine geç, Backspace ile geri dön, yapıştırma desteği
const otpInputs = [...document.querySelectorAll('.otp-input')];
const gizliKod = document.getElementById('tamKod');

const kodGuncelle = () => {
    if (gizliKod) gizliKod.value = otpInputs.map(i => i.value).join('');
};

otpInputs.forEach((input, i) => {
    input.addEventListener('input', () => {
        input.value = input.value.replace(/\D/g, '').slice(0, 1);
        if (input.value && i < otpInputs.length - 1) otpInputs[i + 1].focus();
        kodGuncelle();
    });
    input.addEventListener('keydown', e => {
        if (e.key === 'Backspace' && !input.value && i > 0) otpInputs[i - 1].focus();
    });
    input.addEventListener('paste', e => {
        e.preventDefault();
        const rakamlar = e.clipboardData.getData('text').replace(/\D/g, '').slice(0, 6);
        otpInputs.forEach((el, idx) => el.value = rakamlar[idx] || '');
        kodGuncelle();
        if (rakamlar.length) otpInputs[Math.min(rakamlar.length, 5)].focus();
    });
});
if (otpInputs.length) otpInputs[0].focus();
