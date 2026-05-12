// ClearStep - site.js

// Modal open/close
function openModal(id) {
    document.getElementById(id).classList.add('open');
}
function closeModal(id) {
    document.getElementById(id).classList.remove('open');
}

// Role toggle on login page
document.addEventListener('DOMContentLoaded', function () {
    const roleBtns = document.querySelectorAll('.role-btn');
    const studentIdLabel = document.getElementById('idFieldLabel');

    roleBtns.forEach(btn => {
        btn.addEventListener('click', function () {
            roleBtns.forEach(b => b.classList.remove('active'));
            this.classList.add('active');
            const role = this.dataset.role;
            document.getElementById('roleInput').value = role;
            if (studentIdLabel) {
                studentIdLabel.textContent = role === 'student' ? 'Student ID' : 'Staff ID';
            }
        });
    });

    // Update clearance modal pre-fill
    const updateBtns = document.querySelectorAll('.btn-update');
    updateBtns.forEach(btn => {
        btn.addEventListener('click', function () {
            const studentId = this.dataset.studentId;
            const studentName = this.dataset.studentName;
            const currentStatus = this.dataset.status;
            document.getElementById('modalStudentName').textContent = 'Student: ' + studentName + ' (' + studentId + ')';
            document.getElementById('modalStudentId').value = studentId;
            document.getElementById('modalStatus').value = currentStatus;
            openModal('updateModal');
        });
    });
});
