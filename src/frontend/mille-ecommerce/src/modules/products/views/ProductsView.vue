<template>
  <div class="-mx-4 -mt-6 pb-16">
    <section class="border-b border-border">
      <div class="container mx-auto px-5 py-12 sm:px-8 sm:py-16">
        <p class="mb-3 text-xs font-semibold uppercase tracking-[0.18em] text-muted-foreground">The collection</p>
        <div class="flex flex-col gap-5 sm:flex-row sm:items-end sm:justify-between">
          <h1 class="font-serif text-4xl font-medium tracking-tight sm:text-5xl">
            {{ activeCategoryName }}
          </h1>
          <p class="max-w-md text-sm leading-6 text-muted-foreground">
            Discover simple, versatile pieces carefully curated for your everyday wardrobe.
          </p>
        </div>
      </div>
    </section>

    <div class="container mx-auto px-5 sm:px-8">
      <div class="flex flex-col gap-4 border-b border-border py-5 lg:flex-row lg:items-center lg:justify-between">
        <div class="flex gap-2 overflow-x-auto pb-1 lg:max-w-[70%]">
          <button
            type="button"
            class="shrink-0 border px-4 py-2 text-sm transition-colors"
            :class="
              !categoryId ? 'border-foreground bg-foreground text-background' : 'border-border hover:border-foreground'
            "
            @click="selectCategory(undefined)"
          >
            Tất cả
          </button>
          <button
            v-for="category in categories"
            :key="category.id"
            type="button"
            class="shrink-0 border px-4 py-2 text-sm transition-colors"
            :class="
              categoryId === category.id
                ? 'border-foreground bg-foreground text-background'
                : 'border-border hover:border-foreground'
            "
            @click="selectCategory(category.id)"
          >
            {{ category.name }}
          </button>
        </div>

        <div class="flex w-full items-center gap-2 lg:w-[320px]">
          <div class="relative flex-1">
            <Search class="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
            <Input v-model="keyword" placeholder="Search products..." class="h-10 pl-9" @keyup.enter="onSearch" />
          </div>
          <Button variant="outline" class="h-10 shrink-0" @click="onSearch"> Search </Button>
        </div>
      </div>

      <div class="flex items-center justify-between py-6">
        <p class="text-sm text-muted-foreground">
          <span class="font-medium text-foreground">{{ pagination.totalCount }}</span>
          <span class="ml-1">products found</span>
        </p>
      </div>

      <!-- Error -->
      <p
        v-if="errorMessage"
        class="mb-6 border border-destructive/30 bg-destructive/5 px-4 py-3 text-sm text-destructive"
      >
        {{ errorMessage }}
      </p>

      <!-- Loading -->
      <div v-if="isLoading" class="grid grid-cols-2 gap-x-3 gap-y-8 sm:grid-cols-3 lg:gap-x-5 xl:grid-cols-4">
        <ProductCardSkeleton v-for="n in 8" :key="n" />
      </div>

      <!-- Empty -->
      <div
        v-else-if="products.length === 0"
        class="flex flex-col items-center justify-center gap-3 border-y border-border py-20 text-center"
      >
        <PackageSearch class="h-10 w-10 text-muted-foreground" />
        <p class="font-medium">No matching products found</p>
        <p class="text-sm text-muted-foreground">Try a different keyword or category</p>
        <Button variant="outline" class="mt-2 rounded-none" @click="resetFilters"> Remove filters </Button>
      </div>

      <!-- Data -->
      <div v-else class="grid grid-cols-2 gap-x-3 gap-y-8 sm:grid-cols-3 lg:gap-x-5 xl:grid-cols-4">
        <ProductCard v-for="product in products" :key="product.id" :product="product" />
      </div>

      <!-- Pagination -->
      <div v-if="pagination.totalPages > 1" class="mt-12 flex items-center justify-center gap-2">
        <Button variant="outline" size="sm" class="rounded-none" :disabled="page <= 1" @click="goToPage(page - 1)">
          Previous
        </Button>
        <span class="text-sm text-muted-foreground"> {{ pagination.page }} / {{ pagination.totalPages }} </span>
        <Button
          variant="outline"
          size="sm"
          class="rounded-none"
          :disabled="page >= pagination.totalPages"
          @click="goToPage(page + 1)"
        >
          Next
        </Button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import { PackageSearch, Search } from 'lucide-vue-next'

import { Input } from '@/components/ui/input'
import { Button } from '@/components/ui/button'

import { useGetProducts } from '../composables/useGetProducts.ts'
import { useGetCategories } from '@/modules/categories/composables/useGetCategories'
import ProductCard from '../components/ProductCard.vue'
import ProductCardSkeleton from '../components/ProductCardSkeleton.vue'

const { products, pagination, isLoading, errorMessage, fetchProducts } = useGetProducts()
const { categories, fetchCategories } = useGetCategories()
const route = useRoute()

// Pagination state
const page = ref(1)
const pageSize = ref(12)
const keyword = ref<string | undefined>(undefined)
const categoryId = ref<number | undefined>(undefined)

const activeCategoryName = computed(
  () => categories.value.find((category) => category.id === categoryId.value)?.name ?? 'All products',
)

async function loadProducts() {
  await fetchProducts({
    page: page.value,
    pageSize: pageSize.value,
    includeDeleted: false,
    keyword: keyword.value,
    categoryId: categoryId.value,
  })
}

async function goToPage(next: number) {
  if (next < 1 || next > pagination.value.totalPages) return
  page.value = next
  await loadProducts()
}

async function onSearch() {
  page.value = 1
  await loadProducts()
}

async function selectCategory(id: number | undefined) {
  categoryId.value = id
  page.value = 1
  await loadProducts()
}

async function resetFilters() {
  keyword.value = undefined
  categoryId.value = undefined
  page.value = 1
  await loadProducts()
}

watch(
  () => route.query.categoryId,
  async (value) => {
    const nextCategoryId = typeof value === 'string' && value ? Number(value) : undefined
    if (nextCategoryId !== categoryId.value) {
      categoryId.value = nextCategoryId
      page.value = 1
      await loadProducts()
    }
  },
)

watch(
  () => route.query.keyword,
  async (value) => {
    keyword.value = typeof value === 'string' ? value : undefined
    page.value = 1
    await loadProducts()
  },
)

onMounted(async () => {
  await fetchCategories({ page: 1, pageSize: 100, includeDeleted: false })
  const categoryParam = route.query.categoryId
  categoryId.value = typeof categoryParam === 'string' && categoryParam ? Number(categoryParam) : undefined
  const keywordParam = route.query.keyword
  keyword.value = typeof keywordParam === 'string' ? keywordParam : undefined
  await loadProducts()
})
</script>
