document.addEventListener('click', function (e) {
	const openId = e.target.getAttribute('data-open');
	if (openId) {
		const el = document.getElementById(openId);
		if (el) el.classList.remove('hidden');
	}
	const closeId = e.target.getAttribute('data-close');
	if (closeId) {
		const el = document.getElementById(closeId);
		if (el) el.classList.add('hidden');
	}
});



