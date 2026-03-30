<template>
  <div class="app-card">
    <div class="app-title">
      <span>📝</span> Todo List
    </div>
    <TaskForm @task-created="onTaskCreated" />
    <TaskList ref="taskListRef" />
  </div>
</template>

<script setup lang="ts">
import { ref } from "vue";
import TaskForm from "./components/TaskForm.vue";
import TaskList from "./components/TaskList.vue";

const taskListRef = ref<InstanceType<typeof TaskList> | null>(null);

const onTaskCreated = () => {
  taskListRef.value?.loadTasks();
};
</script>
