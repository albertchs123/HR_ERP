const leaveApprovalState = {};

function mountLeaveApprovalTable(elementId, items, dotNetRef) {
    unmountLeaveApprovalTable(elementId);

    const { createApp, ref, computed } = Vue;
    const itemsRef = ref(items);

    const app = createApp({
        setup() {
            const search = ref('');
            const statusFilter = ref('Pending');
            const sortKey = ref('startDate');
            const sortDir = ref('desc');
            const currentPage = ref(1);
            const pageSize = ref(10);

            const filtered = computed(() => {
                let result = itemsRef.value;
                if (statusFilter.value !== 'All') {
                    result = result.filter(i => i.status === statusFilter.value);
                }
                if (search.value.trim() !== '') {
                    const q = search.value.toLowerCase();
                    result = result.filter(i =>
                        (i.employeeName || '').toLowerCase().includes(q) ||
                        (i.departmentName || '').toLowerCase().includes(q) ||
                        (i.leaveTypeName || '').toLowerCase().includes(q) ||
                        (i.reason || '').toLowerCase().includes(q)
                    );
                }
                return result;
            });

            const sorted = computed(() => {
                const arr = [...filtered.value];
                const key = sortKey.value;
                const dir = sortDir.value === 'asc' ? 1 : -1;
                arr.sort((a, b) => {
                    let va = a[key], vb = b[key];
                    if (key === 'startDate' || key === 'endDate') { va = new Date(va); vb = new Date(vb); }
                    if (typeof va === 'string') va = va.toLowerCase();
                    if (typeof vb === 'string') vb = vb.toLowerCase();
                    if (va < vb) return -1 * dir;
                    if (va > vb) return 1 * dir;
                    return 0;
                });
                return arr;
            });

            const totalPages = computed(() => Math.max(1, Math.ceil(sorted.value.length / pageSize.value)));

            const paginated = computed(() => {
                if (currentPage.value > totalPages.value) currentPage.value = totalPages.value;
                const start = (currentPage.value - 1) * pageSize.value;
                return sorted.value.slice(start, start + pageSize.value);
            });

            function sortBy(key) {
                if (sortKey.value === key) {
                    sortDir.value = sortDir.value === 'asc' ? 'desc' : 'asc';
                } else {
                    sortKey.value = key;
                    sortDir.value = 'asc';
                }
            }

            function goToPage(p) {
                if (p >= 1 && p <= totalPages.value) currentPage.value = p;
            }

            function fmtDate(d) {
                return new Date(d).toLocaleDateString('id-ID');
            }

            function approve(id) {
                if (!confirm('Setujui pengajuan ini?')) return;
                dotNetRef.invokeMethodAsync('ApproveFromJs', id);
            }

            function reject(id) {
                const reason = prompt('Alasan penolakan (opsional):', '');
                if (reason === null) return;
                dotNetRef.invokeMethodAsync('RejectFromJs', id, reason || null);
            }

            function statusBadgeClass(status) {
                if (status === 'Approved') return 'badge bg-success';
                if (status === 'Rejected') return 'badge bg-danger';
                return 'badge bg-warning text-dark';
            }

            return {
                search, statusFilter, sortKey, sortDir, currentPage, pageSize,
                paginated, sorted, totalPages, sortBy, goToPage, fmtDate, approve, reject, statusBadgeClass
            };
        },
        template: `
        <div>
            <div class="row mb-3 g-2 align-items-end">
                <div class="col-md-4">
                    <label class="form-label small mb-1">Cari</label>
                    <input class="form-control form-control-sm" v-model="search" placeholder="Nama, departemen, jenis, alasan..." />
                </div>
                <div class="col-md-3">
                    <label class="form-label small mb-1">Status</label>
                    <select class="form-select form-select-sm" v-model="statusFilter">
                        <option value="All">Semua</option>
                        <option value="Pending">Pending</option>
                        <option value="Approved">Approved</option>
                        <option value="Rejected">Rejected</option>
                    </select>
                </div>
                <div class="col-md-3">
                    <label class="form-label small mb-1">Per halaman</label>
                    <select class="form-select form-select-sm" v-model.number="pageSize">
                        <option :value="5">5</option>
                        <option :value="10">10</option>
                        <option :value="25">25</option>
                        <option :value="50">50</option>
                    </select>
                </div>
                <div class="col-md-2 text-end">
                    <span class="text-muted small">{{ sorted.length }} data</span>
                </div>
            </div>

            <table class="table table-sm table-bordered table-hover">
                <thead class="table-light">
                    <tr>
                        <th style="cursor:pointer" @click="sortBy('employeeName')">Karyawan <span v-if="sortKey==='employeeName'">{{ sortDir === 'asc' ? '▲' : '▼' }}</span></th>
                        <th style="cursor:pointer" @click="sortBy('departmentName')">Departemen <span v-if="sortKey==='departmentName'">{{ sortDir === 'asc' ? '▲' : '▼' }}</span></th>
                        <th style="cursor:pointer" @click="sortBy('leaveTypeName')">Jenis <span v-if="sortKey==='leaveTypeName'">{{ sortDir === 'asc' ? '▲' : '▼' }}</span></th>
                        <th style="cursor:pointer" @click="sortBy('startDate')">Tanggal <span v-if="sortKey==='startDate'">{{ sortDir === 'asc' ? '▲' : '▼' }}</span></th>
                        <th style="cursor:pointer" @click="sortBy('totalDays')">Hari <span v-if="sortKey==='totalDays'">{{ sortDir === 'asc' ? '▲' : '▼' }}</span></th>
                        <th>Alasan</th>
                        <th style="cursor:pointer" @click="sortBy('status')">Status <span v-if="sortKey==='status'">{{ sortDir === 'asc' ? '▲' : '▼' }}</span></th>
                        <th></th>
                    </tr>
                </thead>
                <tbody>
                    <tr v-for="r in paginated" :key="r.id">
                        <td>{{ r.employeeName }}</td>
                        <td>{{ r.departmentName }}</td>
                        <td>{{ r.leaveTypeName }}</td>
                        <td>{{ fmtDate(r.startDate) }} - {{ fmtDate(r.endDate) }}</td>
                        <td>{{ r.totalDays }}</td>
                        <td>{{ r.reason }}</td>
                        <td><span :class="statusBadgeClass(r.status)">{{ r.status }}</span></td>
                        <td>
                            <button v-if="r.status === 'Pending'" class="btn btn-sm btn-success me-1" @click="approve(r.id)">Setuju</button>
                            <button v-if="r.status === 'Pending'" class="btn btn-sm btn-danger" @click="reject(r.id)">Tolak</button>
                        </td>
                    </tr>
                    <tr v-if="paginated.length === 0">
                        <td colspan="8" class="text-center text-muted">Tidak ada data</td>
                    </tr>
                </tbody>
            </table>

            <nav v-if="totalPages > 1">
                <ul class="pagination pagination-sm">
                    <li class="page-item" :class="{disabled: currentPage === 1}">
                        <a class="page-link" href="#" @click.prevent="goToPage(currentPage - 1)">&laquo;</a>
                    </li>
                    <li class="page-item" v-for="p in totalPages" :key="p" :class="{active: p === currentPage}">
                        <a class="page-link" href="#" @click.prevent="goToPage(p)">{{ p }}</a>
                    </li>
                    <li class="page-item" :class="{disabled: currentPage === totalPages}">
                        <a class="page-link" href="#" @click.prevent="goToPage(currentPage + 1)">&raquo;</a>
                    </li>
                </ul>
            </nav>
        </div>
        `
    });

    app.mount('#' + elementId);
    leaveApprovalState[elementId] = { app, itemsRef, dotNetRef };
}

function updateLeaveApprovalTable(elementId, items) {
    const state = leaveApprovalState[elementId];
    if (!state) return;
    state.itemsRef.value = items;
}

function unmountLeaveApprovalTable(elementId) {
    const state = leaveApprovalState[elementId];
    if (state) {
        state.app.unmount();
        delete leaveApprovalState[elementId];
    }
}