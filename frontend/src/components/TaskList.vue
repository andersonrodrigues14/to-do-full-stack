<template>
  <div>
    <div class="tabs">
      <button
        v-for="tab in tabs"
        :key="tab.key"
        :class="['tab', { active: activeTab === tab.key }]"
        @click="activeTab = tab.key"
      >
        {{ tab.label }}
      </button>
    </div>

    <ul class="task-list" v-if="filteredTasks.length">
      <li
        v-for="task in filteredTasks"
        :key="task.id"
        :class="['task-item', { completed: task.completedAt }]"
      >
        <div
          class="task-checkbox"
          @click="!task.completedAt && editingTaskId !== task.id && completeTask(task.id)"
          :title="task.completedAt ? 'Concluída' : 'Concluir'"
        ></div>

        <div class="task-content">
          <template v-if="editingTaskId !== task.id">
            <div class="task-description">{{ task.description }}</div>
            <div class="task-date">
              {{ task.completedAt
                ? `Concluída em: ${formatDate(task.completedAt)}`
                : `Criada em: ${formatDate(task.createdAt)}`
              }}
            </div>
          </template>
          <template v-else>
            <input
              v-model="editedDescription"
              class="edit-input"
              type="text"
              @keyup.enter="saveEdit(task.id)"
            />
          </template>
        </div>

        <div class="task-actions" v-if="!task.completedAt">
          <button
            v-if="editingTaskId !== task.id"
            class="btn-edit"
            @click="startEdit(task)"
          >
            Editar
          </button>
          <button
            v-else
            class="btn-save"
            @click="saveEdit(task.id)"
          >
            Salvar
          </button>
        </div>
      </li>
    </ul>

    <p v-else class="empty-msg">Nenhuma tarefa encontrada.</p>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from "vue";
import api from "../services/api";
import type { Task } from "../types/Task";

const tabs = [
  { key: "all", label: "Todos" },
  { key: "pending", label: "Pendentes" },
  { key: "completed", label: "Concluídas" },
] as const;

type TabKey = (typeof tabs)[number]["key"];

const activeTab = ref<TabKey>("all");
const tasks = ref<Task[]>([]);
const editingTaskId = ref<number | null>(null);
const editedDescription = ref("");

const filteredTasks = computed(() => {
  if (activeTab.value === "pending") return tasks.value.filter((t) => !t.completedAt);
  if (activeTab.value === "completed") return tasks.value.filter((t) => t.completedAt);
  return tasks.value;
});

const loadTasks = async () => {
  const response = await api.get<Task[]>("/tasks");
  tasks.value = response.data;
};

const startEdit = (task: Task) => {
  editingTaskId.value = task.id;
  editedDescription.value = task.description;
};

const saveEdit = async (id: number) => {
  await api.put(`/tasks/${id}`, { description: editedDescription.value });
  editingTaskId.value = null;
  editedDescription.value = "";
  loadTasks();
};

const completeTask = async (id: number) => {
  await api.patch(`/tasks/${id}/complete`);
  loadTasks();
};

const formatDate = (date: string) => new Date(date).toLocaleDateString();

defineExpose({ loadTasks });

onMounted(loadTasks);
</script>
