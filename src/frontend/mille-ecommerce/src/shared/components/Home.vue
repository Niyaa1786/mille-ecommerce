<template>
  <div class="-mx-4 -mt-6 bg-background text-foreground">
    <section class="border-b border-border">
      <div class="container mx-auto grid min-h-[520px] grid-cols-1 lg:grid-cols-12">
        <div class="flex flex-col justify-center px-5 py-16 sm:px-8 lg:col-span-5 lg:py-20 lg:pr-14">
          <p
            class="mb-5 flex items-center gap-3 text-xs font-semibold uppercase tracking-[0.22em] text-muted-foreground"
          >
            <span class="h-px w-8 bg-foreground"></span>
            Mille Store
          </p>
          <h1
            class="max-w-[11ch] font-serif text-5xl font-medium leading-[0.96] tracking-tight sm:text-6xl lg:text-7xl"
          >
            Clothes you'll
            <span class="italic">actually</span>
            reach for.
          </h1>
          <p class="mt-7 max-w-md text-base leading-7 text-muted-foreground">
            A small, considered edit of everyday pieces — easy to wear, effortless to combine, and made to stay in your
            wardrobe.
          </p>
          <div class="mt-8 flex flex-wrap items-center gap-5">
            <RouterLink to="/products">
              <Button size="lg" class="h-12 rounded-none px-7">
                Shop new arrivals
                <ArrowRight class="ml-2 h-4 w-4" />
              </Button>
            </RouterLink>
            <a href="#collections" class="group flex items-center gap-2 text-sm font-medium">
              Browse categories
              <span class="transition-transform group-hover:translate-x-1">→</span>
            </a>
          </div>
        </div>

        <div class="relative min-h-[420px] overflow-hidden bg-primary lg:col-span-7 lg:min-h-[520px]">
          <img
            v-if="heroImage"
            :src="heroImage"
            alt="Mille collection"
            class="absolute inset-0 h-full w-full object-cover transition-transform duration-700 hover:scale-[1.02]"
          />
          <div v-else class="absolute inset-0 flex items-center justify-center">
            <span class="font-serif text-5xl italic text-primary-foreground/80">Mille</span>
          </div>
          <div
            class="absolute bottom-5 right-5 border border-white/30 bg-black/35 px-4 py-2.5 text-[11px] uppercase tracking-[0.18em] text-white backdrop-blur-sm"
          >
            The everyday edit
          </div>
        </div>
      </div>
    </section>

    <section class="border-b border-border bg-card">
      <div class="container mx-auto grid grid-cols-1 divide-y divide-border sm:grid-cols-3 sm:divide-x sm:divide-y-0">
        <div class="flex items-center justify-center gap-3 px-4 py-5 text-sm sm:justify-start">
          <Truck class="h-4 w-4" />
          Free shipping over 500,000₫
        </div>
        <div class="flex items-center justify-center gap-3 px-4 py-5 text-sm sm:justify-start">
          <RotateCcw class="h-4 w-4" />
          Easy 7-day returns
        </div>
        <div class="flex items-center justify-center gap-3 px-4 py-5 text-sm sm:justify-start">
          <Layers3 class="h-4 w-4" />
          Made to layer together
        </div>
      </div>
    </section>

    <section id="collections" class="container mx-auto px-5 py-16 sm:px-8 sm:py-20">
      <div class="mb-8 flex items-end justify-between gap-4">
        <div>
          <p class="mb-2 text-xs font-semibold uppercase tracking-[0.18em] text-muted-foreground">Explore</p>
          <h2 class="font-serif text-3xl font-medium sm:text-4xl">Shop by category</h2>
        </div>
        <RouterLink to="/products" class="group shrink-0 text-sm font-medium">
          View all products
          <ArrowUpRight
            class="ml-1 inline h-4 w-4 transition-transform group-hover:-translate-y-0.5 group-hover:translate-x-0.5"
          />
        </RouterLink>
      </div>

      <div v-if="isLoadingCategories" class="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-6">
        <Skeleton v-for="n in 6" :key="n" class="aspect-[3/4] rounded-none" />
      </div>

      <div v-else class="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-6">
        <RouterLink
          v-for="cat in categoryTiles"
          :key="cat.id"
          :to="`/products?categoryId=${cat.id}`"
          class="group relative aspect-[3/4] overflow-hidden border border-border bg-primary"
        >
          <img
            v-if="cat.image"
            :src="cat.image"
            :alt="cat.name"
            class="h-full w-full object-cover transition-transform duration-500 group-hover:scale-105"
          />
          <div v-else class="flex h-full w-full items-center justify-center">
            <span class="text-sm text-primary-foreground">{{ cat.name }}</span>
          </div>
          <div class="absolute inset-0 bg-gradient-to-t from-black/70 via-black/5 to-transparent"></div>
          <span
            class="absolute bottom-4 left-4 right-4 flex items-end justify-between font-serif text-lg italic text-white"
          >
            {{ cat.name }}
            <ArrowUpRight class="h-4 w-4 opacity-0 transition-all group-hover:translate-x-1 group-hover:opacity-100" />
          </span>
        </RouterLink>
      </div>
    </section>

    <section class="border-y border-border bg-primary text-primary-foreground">
      <div
        class="container mx-auto grid grid-cols-1 gap-10 px-5 py-16 sm:px-8 lg:grid-cols-12 lg:items-center lg:py-20"
      >
        <div class="lg:col-span-7 lg:pr-12">
          <p class="text-xs font-semibold uppercase tracking-[0.18em] text-primary-foreground/55">Our philosophy</p>
          <p class="mt-5 font-serif text-3xl italic leading-[1.15] sm:text-4xl lg:text-5xl">
            "We're not chasing trends. Mille is the handful of pieces you rebuild every outfit around."
          </p>
          <p class="mt-8 text-sm text-primary-foreground/60">— Mille Store, on staying simple</p>
        </div>
        <div class="lg:col-span-5">
          <div class="aspect-4/5 w-full overflow-hidden bg-muted">
            <img
              v-if="editorialImage"
              :src="editorialImage"
              alt="Mille Store editorial"
              class="h-full w-full object-cover"
            />
          </div>
        </div>
      </div>
    </section>

    <section class="container mx-auto px-5 py-16 sm:px-8 sm:py-20">
      <div class="mb-8 flex items-end justify-between gap-4">
        <div>
          <p class="mb-2 text-xs font-semibold uppercase tracking-[0.18em] text-muted-foreground">Just landed</p>
          <h2 class="font-serif text-3xl font-medium sm:text-4xl">New arrivals</h2>
        </div>
        <RouterLink to="/products" class="group shrink-0 text-sm font-medium">
          View all products
          <ArrowUpRight
            class="ml-1 inline h-4 w-4 transition-transform group-hover:-translate-y-0.5 group-hover:translate-x-0.5"
          />
        </RouterLink>
      </div>

      <p v-if="errorMessage" class="text-sm text-destructive">{{ errorMessage }}</p>

      <div v-if="isLoadingProducts" class="grid grid-cols-2 gap-4 sm:grid-cols-3 xl:grid-cols-4">
        <ProductCardSkeleton v-for="n in 8" :key="n" />
      </div>

      <div v-else-if="newArrivals.length === 0" class="py-16 text-center text-muted-foreground">
        No products yet — check back soon.
      </div>

      <div v-else class="grid grid-cols-2 gap-4 sm:grid-cols-3 xl:grid-cols-4">
        <ProductCard v-for="product in newArrivals" :key="product.id" :product="product" />
      </div>
    </section>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted } from 'vue'
import { RouterLink } from 'vue-router'
import { ArrowRight, ArrowUpRight, Layers3, RotateCcw, Truck } from 'lucide-vue-next'

import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'

import { useGetProducts } from '@/modules/products/composables/useGetProducts'
import ProductCard from '@/modules/products/components/ProductCard.vue'
import ProductCardSkeleton from '@/modules/products/components/ProductCardSkeleton.vue'
import { useGetCategories } from '@/modules/categories/composables/useGetCategories'

const { products, isLoading: isLoadingProducts, errorMessage, fetchProducts } = useGetProducts()
const { categories, isLoading: isLoadingCategories, fetchCategories } = useGetCategories()

const newArrivals = computed(() => products.value.slice(0, 8))

const heroImage = computed(() => products.value.find((p) => p.thumbnailUrl)?.thumbnailUrl ?? null)

const editorialImage = computed(() => {
  const withImage = products.value.filter((p) => p.thumbnailUrl)
  return withImage[Math.min(11)]?.thumbnailUrl ?? withImage[0]?.thumbnailUrl ?? null
})

const categoryTiles = computed(() =>
  categories.value.slice(0, 6).map((cat) => ({
    id: cat.id,
    name: cat.name,
    image: products.value.find((p) => p.categoryName === cat.name)?.thumbnailUrl ?? null,
  })),
)

onMounted(() => {
  fetchProducts({ page: 1, pageSize: 20, includeDeleted: false })
  fetchCategories({ page: 1, pageSize: 6, includeDeleted: false })
})
</script>
