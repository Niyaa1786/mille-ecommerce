<template>
  <div class="-mx-4 -mt-6">
    <!-- Loading -->
    <div v-if="isLoading" class="container mx-auto grid grid-cols-1 gap-8 px-4 py-10 lg:grid-cols-12">
      <Skeleton class="aspect-[4/5] w-full rounded-none lg:col-span-7" />
      <div class="flex flex-col gap-5 lg:col-span-5">
        <Skeleton class="h-4 w-1/3" />
        <Skeleton class="h-12 w-4/5" />
        <Skeleton class="h-8 w-1/3" />
        <Skeleton class="h-24 w-full" />
        <Skeleton class="h-12 w-full" />
      </div>
    </div>

    <!-- Error -->
    <div
      v-else-if="errorMessage"
      class="flex flex-col items-center justify-center gap-2 rounded-lg border border-dashed py-20 text-center"
    >
      <PackageX class="h-10 w-10 text-muted-foreground" />
      <p class="font-medium">{{ errorMessage }}</p>
      <Button variant="outline" size="sm" @click="loadProduct">Retry</Button>
    </div>

    <!-- Data -->
    <div v-else-if="product" class="pb-16">
      <div class="container mx-auto px-4 pt-6">
        <RouterLink
          to="/products"
          class="inline-flex items-center gap-2 text-sm text-muted-foreground transition-colors hover:text-foreground"
        >
          <ChevronLeft class="h-4 w-4" />
          Back to products
        </RouterLink>
      </div>

      <div class="container mx-auto grid grid-cols-1 gap-8 px-4 py-8 lg:grid-cols-12 lg:items-start">
        <!-- Gallery -->
        <div
          class="grid gap-3 lg:col-span-7"
          :class="product.images.length > 1 ? 'sm:grid-cols-[5rem_1fr]' : 'sm:grid-cols-1'"
        >
          <div
            v-if="product.images.length > 1"
            class="order-2 flex gap-2 overflow-x-auto sm:order-1 sm:flex-col sm:overflow-visible"
          >
            <button
              v-for="(image, index) in product.images"
              :key="image.id"
              type="button"
              class="h-16 w-16 shrink-0 overflow-hidden border bg-muted transition-all sm:h-20 sm:w-20"
              :class="
                activeImage === image.imageUrl
                  ? 'border-foreground opacity-100'
                  : 'border-transparent opacity-60 hover:opacity-100'
              "
              :aria-label="`View product image ${index + 1}`"
              @click="activeImage = image.imageUrl"
            >
              <img :src="image.imageUrl" :alt="`${product.name} ${index + 1}`" class="h-full w-full object-cover" />
            </button>
          </div>

          <div class="order-1 aspect-[4/5] overflow-hidden bg-muted sm:order-2">
            <img v-if="activeImage" :src="activeImage" :alt="product.name" class="h-full w-full object-cover" />
            <div v-else class="flex h-full w-full items-center justify-center text-muted-foreground">
              <ImageOff class="h-10 w-10" />
            </div>
          </div>
        </div>

        <!-- Info -->
        <div class="lg:col-span-5 lg:sticky lg:top-24">
          <p class="text-xs font-medium uppercase tracking-[0.18em] text-muted-foreground">
            {{ product.categoryName }}
          </p>
          <h1 class="mt-3 max-w-[16ch] font-serif text-4xl font-medium leading-[1.05] tracking-tight sm:text-5xl">
            {{ product.name }}
          </h1>

          <Badge v-if="product.status !== 'Active'" variant="secondary" class="mt-5 rounded-none">
            {{ PRODUCT_STATUS_LABELS[product.status] }}
          </Badge>

          <div class="mt-6 font-serif text-2xl font-medium">
            {{
              product.status === 'Contact' ? 'Please contact us' : formatCurrency(selectedVariant?.price ?? minPrice)
            }}
          </div>

          <!-- Variant selection -->
          <div class="mt-8 space-y-6">
            <div v-if="hasSizes" class="space-y-3">
              <div class="flex items-center justify-between">
                <h3 class="text-sm font-medium">Size</h3>
                <span v-if="selectedSize" class="text-sm text-muted-foreground">{{ selectedSize }}</span>
              </div>
              <div class="grid grid-cols-5 gap-2">
                <button
                  v-for="size in sizes"
                  :key="size"
                  type="button"
                  class="h-11 border text-sm transition-all"
                  :class="
                    selectedSize === size
                      ? 'border-foreground bg-foreground text-background'
                      : 'border-border hover:border-foreground'
                  "
                  @click="selectedSize = size"
                >
                  {{ size }}
                </button>
              </div>
            </div>

            <div v-if="hasColors" class="space-y-3">
              <div class="flex items-center justify-between">
                <h3 class="text-sm font-medium">Color</h3>
                <span v-if="selectedColor" class="text-sm text-muted-foreground">{{ selectedColor }}</span>
              </div>
              <div class="flex flex-wrap gap-2">
                <button
                  v-for="color in colors"
                  :key="color"
                  type="button"
                  class="border px-4 py-2.5 text-sm transition-all"
                  :class="
                    selectedColor === color
                      ? 'border-foreground bg-foreground text-background'
                      : 'border-border hover:border-foreground'
                  "
                  @click="selectedColor = color"
                >
                  {{ color }}
                </button>
              </div>
            </div>

            <p v-if="!selectedVariant" class="text-sm text-destructive">This combination is currently unavailable.</p>
            <p v-else-if="selectedVariant.stock === 0" class="text-sm text-destructive">Out of stock.</p>
            <p v-else class="text-sm text-muted-foreground">{{ selectedVariant.stock }} item(s) in stock</p>

            <!-- Quantity -->
            <div class="flex items-center justify-between border-y border-border py-4">
              <span class="text-sm font-medium">Quantity</span>
              <div class="flex items-center border border-border">
                <Button type="button" variant="ghost" size="icon-sm" :disabled="quantity <= 1" @click="quantity--">
                  <Minus class="h-4 w-4" />
                </Button>
                <span class="w-10 text-center text-sm">{{ quantity }}</span>
                <Button
                  type="button"
                  variant="ghost"
                  size="icon-sm"
                  :disabled="!!selectedVariant && quantity >= selectedVariant.stock"
                  @click="quantity++"
                >
                  <Plus class="h-4 w-4" />
                </Button>
              </div>
            </div>

            <p v-if="addToCartError" class="text-sm text-destructive">{{ addToCartError }}</p>

            <Button
              class="h-12 w-full rounded-none text-base"
              size="lg"
              :disabled="!canAddToCart || isAddingToCart"
              @click="handleAddToCart"
            >
              <ShoppingCart class="mr-2 h-4 w-4" />
              {{ isAddingToCart ? 'Adding...' : 'Add to cart' }}
            </Button>

            <div class="grid grid-cols-3 divide-x divide-border border-y border-border py-4 text-center">
              <div class="flex flex-col items-center gap-2 px-2 text-xs text-muted-foreground">
                <Truck class="h-4 w-4 text-foreground" />
                Fast shipping
              </div>
              <div class="flex flex-col items-center gap-2 px-2 text-xs text-muted-foreground">
                <RotateCcw class="h-4 w-4 text-foreground" />
                Easy returns
              </div>
              <div class="flex flex-col items-center gap-2 px-2 text-xs text-muted-foreground">
                <ShieldCheck class="h-4 w-4 text-foreground" />
                Secure checkout
              </div>
            </div>
          </div>
        </div>
      </div>

      <div v-if="product.description" class="border-y border-border bg-card">
        <div class="container mx-auto grid grid-cols-1 gap-6 px-4 py-12 lg:grid-cols-12">
          <h2 class="font-serif text-2xl font-medium lg:col-span-3">Details</h2>
          <p class="whitespace-pre-line text-sm leading-7 text-muted-foreground lg:col-span-9">
            {{ product.description }}
          </p>
        </div>
      </div>

      <div class="container mx-auto px-4 pt-12">
        <ProductReviews :product-id="product.id" />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { toast } from 'vue-sonner'
import {
  ChevronLeft,
  ImageOff,
  Minus,
  PackageX,
  Plus,
  RotateCcw,
  ShieldCheck,
  ShoppingCart,
  Truck,
} from 'lucide-vue-next'

import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { Skeleton } from '@/components/ui/skeleton'

import { useGetProduct } from '../composables/useGetProduct'
import { useAddToCart } from '@/modules/carts/composables/useAddToCart'
import ProductReviews from '@/modules/reviews/components/ProductReviews.vue'
import { PRODUCT_STATUS_LABELS } from '../types/product'
import { formatCurrency } from '@/shared/utils/format'

const route = useRoute()
const { product, isLoading, errorMessage, fetchProduct } = useGetProduct()
const { isLoading: isAddingToCart, errorMessage: addToCartError, addToCart } = useAddToCart()

const activeImage = ref<string | null>(null)
const selectedSize = ref<string | null>(null)
const selectedColor = ref<string | null>(null)
const quantity = ref(1)

const sizes = computed(() => {
  if (!product.value) return []
  return [...new Set(product.value.variants.map((v) => v.size).filter(Boolean))] as string[]
})

const colors = computed(() => {
  if (!product.value) return []
  return [...new Set(product.value.variants.map((v) => v.color).filter(Boolean))] as string[]
})

const hasSizes = computed(() => sizes.value.length > 0)
const hasColors = computed(() => colors.value.length > 0)

const minPrice = computed(() => {
  if (!product.value || product.value.variants.length === 0) return 0
  return Math.min(...product.value.variants.map((v) => v.price))
})

const selectedVariant = computed(() => {
  if (!product.value) return null
  return (
    product.value.variants.find((v) => {
      const sizeMatches = hasSizes.value ? v.size === selectedSize.value : true
      const colorMatches = hasColors.value ? v.color === selectedColor.value : true
      return sizeMatches && colorMatches
    }) ?? null
  )
})

const canAddToCart = computed(() => !!selectedVariant.value && selectedVariant.value.stock > 0 && quantity.value > 0)

function initSelection() {
  if (!product.value) return

  const images = product.value.images ?? []

  if (images.length === 0) {
    activeImage.value = null
  } else {
    const thumbnailUrl = images.find((image) => image.isThumbnail)?.imageUrl
    activeImage.value = thumbnailUrl || images[0]?.imageUrl || null
  }

  selectedSize.value = product.value.variants[0]?.size ?? null
  selectedColor.value = product.value.variants[0]?.color ?? null
  quantity.value = 1
}

async function loadProduct() {
  const id = route.params.id as string
  await fetchProduct(id)
  initSelection()
}

watch(selectedVariant, () => {
  quantity.value = 1
})

async function handleAddToCart() {
  if (!selectedVariant.value) return

  const success = await addToCart({
    productVariantId: selectedVariant.value.id,
    quantity: quantity.value,
  })

  if (success) {
    toast.success(`Added "${product.value?.name}" to your cart`)
  } else {
    toast.error(addToCartError.value ?? 'Failed to add item to cart.')
  }
}

onMounted(loadProduct)
</script>
