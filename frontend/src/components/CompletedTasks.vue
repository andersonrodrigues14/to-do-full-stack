<template>
  <div class="completed-section" v-if="tasks.length">
    <div class="section-title">Concluídas</div>

    <ul class="task-list">
      <li class="task-item completed" v-for="task in tasks" :key="task.id">
        <div class="task-checkbox"></div>
        <div class="task-content">
          <div class="task-description">{{ task.description }}</div>
          <div class="task-date">Concluída em: {{ formatDate(task.completedAt!) }}</div>
        </div>
      </li>
    </ul>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted } from "vue";
import api from "../services/api";
import type { Task } from "../types/Task";

const tasks = ref<Task[]>([]);

const loadTasks = async () => {
  const response = await api.get<Task[]>("/tasks/completed");
  tasks.value = response.data;
};

const formatDate = (date: string) =>
  new Date(date).toLocaleDateString();

onMounted(() => {
  loadTasks();
  window.addEventListener("task-completed", loadTasks);
});

onUnmounted(() => {
  window.removeEventListener("task-completed", loadTasks);
});
</script>
