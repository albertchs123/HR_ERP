const positionApps = {};

function mountPositionTable(elementId, positions, dotNetRef, canManage) {
    unmountPositionTable(elementId);

    const { createApp, ref, computed } = Vue;
    const itemsRef = ref(positions);

    const app = createApp({
        setup() {
            const search = ref('');

            const filtered = computed(() => {
                if (!search.value.trim()) return itemsRef.value;
                const q = search.value.toLowerCase();
                return itemsRef.value.filter(p => (p.name || '').toLowerCase().includes(q));
            });

            function edit(p) {
                dotNetRef.invokeMethodAsync('EditPositionFromJs', p.id, p.name, p.level);
            }

            function remove(p) {
                if (!confirm(`Hapus posisi "${p.name}"?`)) return;
                dotNetRef.invokeMethodAsync('DeletePositionFromJs', p.id);
            }

            return { search, filtered, canManage, edit, remove };
        },
        template: `
        <div class="card shadow-sm border-0">
            <div class="card-body">
                <div class="row mb-3">
                    <div class="col-md-5">
                        <div class="input-group input-group-sm">
                            <span class="input-group-text bg-white"><i class="bi bi-search"></i></span>
                            <input class="form-control" v-model="search" placeholder="Cari posisi..." />
                        </div>
                    </div>
                    <div class="col-md-7 text-end">
                        <span class="text-muted small"><i class="bi bi-card-list"></i> {{ filtered.length }} posisi</span>
                    </div>
                </div>
                <table class="table table-sm table-hover align-middle mb-0">
                    <thead class="table-light">
                        <tr>
                            <th><i class="bi bi-person-badge-fill"></i> Nama Posisi</th>
                            <th>Level</th>
                            <th v-if="canManage" class="text-end">Aksi</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="p in filtered" :key="p.id">
                            <td>{{ p.name }}</td>
                            <td><span class="badge bg-secondary">{{ p.level }}</span></td>
                            <td v-if="canManage" class="text-end">
                                <button class="btn btn-sm btn-outline-primary me-1" @click="edit(p)"><i class="bi bi-pencil-fill"></i> Edit</button>
                                <button class="btn btn-sm btn-outline-danger" @click="remove(p)"><i class="bi bi-trash-fill"></i> Hapus</button>
                            </td>
                        </tr>
                        <tr v-if="filtered.length === 0">
                            <td :colspan="canManage ? 3 : 2" class="text-center text-muted py-4"><i class="bi bi-inbox"></i> Tidak ada data</td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>
        `
    });

    app.mount('#' + elementId);
    positionApps[elementId] = { app, itemsRef };
}

function unmountPositionTable(elementId) {
    const state = positionApps[elementId];
    if (state) {
        state.app.unmount();
        delete positionApps[elementId];
    }
}