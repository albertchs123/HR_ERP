window.mountAttendanceDashboard = function (elementId, recap) {
    const { createApp } = Vue;
    createApp({
        data() {
            return { recap };
        },
        mounted() {
            const ctx = this.$refs.chartCanvas.getContext("2d");
            new Chart(ctx, {
                type: "bar",
                data: {
                    labels: ["Tepat Waktu", "Terlambat"],
                    datasets: [{
                        label: "Jumlah Karyawan",
                        data: [this.recap.totalOnTime, this.recap.totalLate],
                        backgroundColor: ["#17a673", "#ffb020"]
                    }]
                },
                options: { responsive: true, plugins: { legend: { display: false } } }
            });
        },
        template: `
<div>
<canvas ref="chartCanvas" height="120"></canvas>
<table class="table table-sm table-striped mt-3">
<thead><tr><th>Nama</th><th>Departemen</th><th>Check-In</th><th>Check-Out</th><th>Status</th></tr></
thead>
<tbody>
<tr v-for="i in recap.items" :key="i.employeeName + i.checkInTime">
<td>{{ i.employeeName }}</td><td>{{ i.departmentName }}</td>
<td>{{ i.checkInTime }}</td><td>{{ i.checkOutTime }}</td><td>{{ i.status }}</td>
</tr>
</tbody>
</table>
</div>
`
    }).mount("#" + elementId);
};