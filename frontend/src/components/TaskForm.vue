<template>
  <form @submit.prevent="submit" class="task-form">
    <input
      v-model="description"
      type="text"
      placeholder="Adicionar nova tarefa..."
    />
    <button type="submit" :disabled="!description.trim()">Adicionar</button>
  </form>
</template>

<script setup lang="ts">
import { ref } from "vue";
import api from "../services/api";

const emit = defineEmits<{ "task-created": [] }>();
const description = ref("");

const submit = async () => {
  if (!description.value.trim()) return;
  await api.post("/tasks", { description: description.value });
  description.value = "";
  emit("task-created");
};
</script>
